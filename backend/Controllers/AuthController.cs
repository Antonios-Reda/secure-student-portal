using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using SecureStudentPortal.Api.Data;
using SecureStudentPortal.Api.Dtos;
using SecureStudentPortal.Api.Models;
using SecureStudentPortal.Api.Services;
using SecureStudentPortal.Api.Validation;

namespace SecureStudentPortal.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher _passwordHasher;
    private readonly TokenService _tokenService;
    private readonly EncryptionService _encryption;
    private readonly ILogger<AuthController> _logger;

    // A fixed hash used only to keep the login response time the same whether or not
    // the e-mail exists. Without it an attacker could guess which e-mails are registered.
    private static readonly string DummyHash = BCrypt.Net.BCrypt.HashPassword("timing-only", 12);

    public AuthController(AppDbContext db, PasswordHasher passwordHasher, TokenService tokenService,
        EncryptionService encryption, ILogger<AuthController> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _encryption = encryption;
        _logger = logger;
    }

    /// <summary>Creates a student account and its profile.</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        Add(errors, "fullName", InputValidator.ValidateFullName(request.FullName));
        Add(errors, "email", InputValidator.ValidateEmail(request.Email));
        Add(errors, "password", InputValidator.ValidatePassword(request.Password));
        Add(errors, "studentNumber", InputValidator.ValidateStudentNumber(request.StudentNumber));
        Add(errors, "nationalId", InputValidator.ValidateNationalId(request.NationalId));
        Add(errors, "phone", InputValidator.ValidatePhone(request.Phone));

        if (request.Password != request.ConfirmPassword)
            Add(errors, "confirmPassword", "The two passwords do not match.");

        if (errors.Count > 0)
            return ValidationProblem(new ValidationProblemDetails(errors));

        var email = InputValidator.NormaliseEmail(request.Email!);
        var studentNumber = request.StudentNumber!.Trim().ToUpperInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email))
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["email"] = new[] { "An account with this e-mail already exists." }
            }));

        if (await _db.Students.AnyAsync(s => s.StudentNumber == studentNumber))
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["studentNumber"] = new[] { "This student number is already registered." }
            }));

        var user = new User
        {
            Email = email,
            PasswordHash = _passwordHasher.Hash(request.Password!),
            Role = Roles.Student
        };

        var student = new Student
        {
            StudentNumber = studentNumber,
            FullName = request.FullName!.Trim(),
            Department = "Computer Science",       // a new student starts in the default department
            Level = 1,
            Gpa = 0m,
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Address = null,
            // The only place the plain national ID exists is this method's memory.
            NationalIdEncrypted = _encryption.Encrypt(request.NationalId!.Trim())
        };

        user.Student = student;
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        _logger.LogInformation("New student account created: {StudentNumber}.", student.StudentNumber);

        var (token, expiresAt) = _tokenService.CreateToken(user, student);
        return StatusCode(StatusCodes.Status201Created,
            new AuthResponse(token, expiresAt, user.Role, student.FullName, student.Id));
    }

    /// <summary>Checks the e-mail and password and returns a JWT.</summary>
    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "E-mail and password are required." });

        var email = InputValidator.NormaliseEmail(request.Email);
        var user = await _db.Users
            .Include(u => u.Student)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user is null)
        {
            _passwordHasher.Verify(request.Password, DummyHash);   // keep the timing constant
            _logger.LogWarning("Failed sign-in for unknown e-mail {Email} from {Ip}.",
                email, HttpContext.Connection.RemoteIpAddress);
            return Unauthorized(new { message = "Invalid e-mail or password." });
        }

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            _logger.LogWarning("Failed sign-in for {Email} from {Ip}.",
                email, HttpContext.Connection.RemoteIpAddress);
            return Unauthorized(new { message = "Invalid e-mail or password." });
        }

        var (token, expiresAt) = _tokenService.CreateToken(user, user.Student);
        _logger.LogInformation("{Email} signed in as {Role}.", email, user.Role);

        return Ok(new AuthResponse(token, expiresAt, user.Role,
            user.Student?.FullName ?? user.Role, user.Student?.Id));
    }

    /// <summary>
    /// The token is stateless, so signing out means the React app deletes it.
    /// The endpoint exists so the action is logged and the client has one clear call to make.
    /// </summary>
    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        _logger.LogInformation("{Email} signed out.", User.Identity?.Name);
        return NoContent();
    }

    /// <summary>Who am I? Used by the React app after a page refresh.</summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var id = int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var parsed)
            ? parsed : 0;

        var user = await _db.Users.Include(u => u.Student).FirstOrDefaultAsync(u => u.Id == id);
        if (user is null)
            return Unauthorized(new { message = "This account no longer exists." });

        return Ok(new
        {
            role = user.Role,
            email = user.Email,
            displayName = user.Student?.FullName ?? user.Role,
            studentId = user.Student?.Id
        });
    }

    private static void Add(Dictionary<string, string[]> errors, string field, string? message)
    {
        if (message is not null)
            errors[field] = new[] { message };
    }
}
