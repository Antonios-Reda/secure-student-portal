using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureStudentPortal.Api.Data;
using SecureStudentPortal.Api.Models;
using SecureStudentPortal.Api.Services;

namespace SecureStudentPortal.Api.Controllers;

/// <summary>
/// Three small endpoints used only to DEMONSTRATE the security requirements in
/// front of the class. They are administrator-only, and the unsafe one is switched
/// off unless the configuration says Demo:EnableUnsafeEndpoints = true
/// (it is true only in appsettings.Development.json).
///
/// Run this on a local test database only.
/// </summary>
[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/security-demo")]
public class SecurityDemoController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly EncryptionService _encryption;
    private readonly IConfiguration _configuration;
    private readonly ILogger<SecurityDemoController> _logger;

    public SecurityDemoController(AppDbContext db, EncryptionService encryption, IConfiguration configuration,
        ILogger<SecurityDemoController> logger)
    {
        _db = db;
        _encryption = encryption;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// SQL injection, side by side: the same search written the wrong way and the right way.
    /// GET /api/security-demo/sql-injection?term=Ali
    /// </summary>
    [HttpGet("sql-injection")]
    public async Task<IActionResult> SqlInjection([FromQuery] string term = "Ali")
    {
        var unsafeEnabled = _configuration.GetValue<bool>("Demo:EnableUnsafeEndpoints");

        object? unsafeResult = null;
        if (unsafeEnabled)
        {
            // ------------------------------------------------------------------
            // THE WRONG WAY: the user's text is glued into the SQL statement.
            // With term =  ' OR '1'='1   the WHERE clause becomes always true.
            // ------------------------------------------------------------------
            var unsafeSql = "SELECT StudentNumber, FullName FROM Students WHERE FullName LIKE '%" + term + "%'";
            try
            {
                unsafeResult = new
                {
                    sql = unsafeSql,
                    rows = await RunAsync(unsafeSql, null)
                };
            }
            catch (Exception exception)
            {
                // Even the error message leaks information here - that is part of the lesson.
                unsafeResult = new { sql = unsafeSql, error = exception.Message };
            }
        }

        // ----------------------------------------------------------------------
        // THE RIGHT WAY: the text travels as a parameter, never as SQL code.
        // The database treats  ' OR '1'='1  as a literal name to look for.
        // ----------------------------------------------------------------------
        const string safeSql = "SELECT StudentNumber, FullName FROM Students WHERE FullName LIKE @term";
        var safeRows = await RunAsync(safeSql, "%" + term + "%");

        return Ok(new
        {
            term,
            unsafeEnabled,
            @unsafe = unsafeResult,
            safe = new { sql = safeSql, parameter = "%" + term + "%", rows = safeRows }
        });
    }

    /// <summary>
    /// Shows what is really stored for the encrypted field, next to the decrypted value.
    /// GET /api/security-demo/encryption-sample?studentId=1
    /// </summary>
    [HttpGet("encryption-sample")]
    public async Task<IActionResult> EncryptionSample([FromQuery] int studentId = 1)
    {
        var student = await _db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == studentId);
        if (student is null) return NotFound(new { message = "Student not found." });

        return Ok(new
        {
            studentNumber = student.StudentNumber,
            storedInDatabase = student.NationalIdEncrypted,
            decryptedInMemory = _encryption.Decrypt(student.NationalIdEncrypted),
            algorithm = "AES-256-GCM (12-byte nonce + ciphertext + 16-byte tag, base64)",
            note = "The database only ever holds the base64 blob. Without the key file nothing can be read back."
        });
    }

    /// <summary>
    /// Deliberately throws an exception so you can show what the user sees (a short
    /// message plus a reference) and what the log keeps (the full stack trace).
    /// GET /api/security-demo/crash
    /// </summary>
    [HttpGet("crash")]
    public IActionResult Crash()
    {
        _logger.LogInformation("Error-handling demonstration triggered by {Admin}.", User.Identity?.Name);
        throw new InvalidOperationException(
            "Demonstration exception: this message is only written to the application log, never sent to the browser.");
    }

    private async Task<List<string>> RunAsync(string sql, string? parameterValue)
    {
        var rows = new List<string>();
        var connection = _db.Database.GetDbConnection();
        var openedHere = connection.State != ConnectionState.Open;
        if (openedHere) await connection.OpenAsync();

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = sql;

            if (parameterValue is not null)
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = "@term";
                parameter.Value = parameterValue;
                command.Parameters.Add(parameter);
            }

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                rows.Add($"{reader.GetValue(0)} - {reader.GetValue(1)}");
        }
        finally
        {
            if (openedHere) await connection.CloseAsync();
        }

        return rows;
    }
}
