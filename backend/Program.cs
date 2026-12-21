using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SecureStudentPortal.Api.Data;
using SecureStudentPortal.Api.Middleware;
using SecureStudentPortal.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. Logging: console + a protected file log (logs\app-yyyy-MM-dd.log)
// ---------------------------------------------------------------------------
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddProvider(new FileLoggerProvider(Path.Combine(builder.Environment.ContentRootPath, "logs")));

// ---------------------------------------------------------------------------
// 2. Database. SQL Server is the normal choice on Windows.
//    Setting Database:Provider = Sqlite gives a zero-install demo database.
// ---------------------------------------------------------------------------
var providerName = builder.Configuration["Database:Provider"] ?? "SqlServer";
var useSqlite = string.Equals(providerName, "Sqlite", StringComparison.OrdinalIgnoreCase);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (useSqlite)
        options.UseSqlite(builder.Configuration.GetConnectionString("Sqlite") ?? "Data Source=portal.db");
    else
        options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"));
});

// ---------------------------------------------------------------------------
// 3. Our own security services
// ---------------------------------------------------------------------------
builder.Services.AddSingleton<KeyProvider>();
builder.Services.AddSingleton<EncryptionService>();
builder.Services.AddSingleton<PasswordHasher>();
builder.Services.AddSingleton<TokenService>();

// ---------------------------------------------------------------------------
// 4. JWT authentication. The key must come from configuration, never from code.
// ---------------------------------------------------------------------------
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "Jwt:Key is missing or shorter than 32 bytes. Set it in appsettings.Development.json, " +
        "or with 'dotnet user-secrets set \"Jwt:Key\" \"<a long random string>\"'.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers();

// The React dev server runs on another port, so it needs CORS permission.
builder.Services.AddCors(options => options.AddPolicy("frontend", policy => policy
    .WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
    .AllowAnyHeader()
    .AllowAnyMethod()));

// Ten login attempts per minute per client - slows down password guessing.
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("login", limiter =>
    {
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.PermitLimit = 10;
        limiter.QueueLimit = 0;
    });
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

var app = builder.Build();

// ---------------------------------------------------------------------------
// 5. Middleware order matters:
//    errors first (so every later failure is caught), then CORS, then auth.
// ---------------------------------------------------------------------------
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseCors("frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Optional: serve the built React app from this same project (wwwroot).
app.UseDefaultFiles();
app.UseStaticFiles();
if (File.Exists(Path.Combine(app.Environment.WebRootPath ?? app.Environment.ContentRootPath, "index.html")))
    app.MapFallbackToFile("index.html");

// ---------------------------------------------------------------------------
// 6. Create the database if needed and fill it the first time.
// ---------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (useSqlite)
        db.Database.EnsureCreated();   // the demo database has no migrations
    else
        db.Database.Migrate();         // SQL Server: apply EF Core migrations

    DbSeeder.Seed(
        db,
        scope.ServiceProvider.GetRequiredService<PasswordHasher>(),
        scope.ServiceProvider.GetRequiredService<EncryptionService>());
}

app.Run();
