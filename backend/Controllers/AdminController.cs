using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureStudentPortal.Api.Data;
using SecureStudentPortal.Api.Dtos;
using SecureStudentPortal.Api.Models;
using SecureStudentPortal.Api.Services;
using SecureStudentPortal.Api.Validation;

namespace SecureStudentPortal.Api.Controllers;

/// <summary>
/// Administrator dashboard: list, search, add, edit and delete student records.
/// The [Authorize(Roles = Roles.Admin)] attribute is the access control: a student
/// token gets 403 Forbidden before any of this code runs.
/// </summary>
[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly EncryptionService _encryption;
    private readonly PasswordHasher _passwordHasher;
    private readonly ILogger<AdminController> _logger;

    public AdminController(AppDbContext db, EncryptionService encryption, PasswordHasher passwordHasher,
        ILogger<AdminController> logger)
    {
        _db = db;
        _encryption = encryption;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    /// <summary>
    /// Search by name or student number.
    /// EF.Functions.Like sends the search text as a PARAMETER, so a value such as
    ///  ' OR 1=1 --  is searched for literally and never changes the SQL statement.
    /// </summary>
    [HttpGet("students")]
    public async Task<IActionResult> GetStudents([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 20 : pageSize;

        var query = _db.Students.Include(s => s.User).Include(s => s.Grades).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s =>
                EF.Functions.Like(s.FullName, $"%{term}%") ||
                EF.Functions.Like(s.StudentNumber, $"%{term}%"));
        }

        var total = await query.CountAsync();

        var items = await query
            .OrderBy(s => s.StudentNumber)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedResult<AdminStudentDto>(items.Select(ToDto).ToList(), total));
    }

    [HttpGet("students/{id:int}")]
    public async Task<IActionResult> GetStudent(int id)
    {
        var student = await _db.Students.Include(s => s.User).Include(s => s.Grades)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (student is null) return NotFound(new { message = "Student not found." });
        return Ok(ToDto(student));
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var students = await _db.Students.CountAsync();
        var grades = await _db.Grades.CountAsync();

        // The average is computed in memory on purpose: the SQLite provider cannot translate
        // AVG() over a decimal column, and this way SQL Server and SQLite return the same number.
        var gpas = await _db.Students.Select(s => s.Gpa).ToListAsync();
        var averageGpa = gpas.Count == 0 ? 0 : Math.Round(gpas.Average(), 2);

        return Ok(new { students, grades, averageGpa });
    }

    [HttpPost("students")]
    public async Task<IActionResult> CreateStudent([FromBody] CreateStudentRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        Add(errors, "fullName", InputValidator.ValidateFullName(request.FullName));
        Add(errors, "email", InputValidator.ValidateEmail(request.Email));
        Add(errors, "studentNumber", InputValidator.ValidateStudentNumber(request.StudentNumber));
        Add(errors, "nationalId", InputValidator.ValidateNationalId(request.NationalId));
        Add(errors, "department", InputValidator.ValidateDepartment(request.Department));
        Add(errors, "level", InputValidator.ValidateLevel(request.Level));
        Add(errors, "gpa", InputValidator.ValidateGpa(request.Gpa ?? 0m));
        Add(errors, "phone", InputValidator.ValidatePhone(request.Phone));
        Add(errors, "address", InputValidator.ValidateAddress(request.Address));
        if (!string.IsNullOrWhiteSpace(request.InitialPassword))
            Add(errors, "initialPassword", InputValidator.ValidatePassword(request.InitialPassword));

        if (errors.Count > 0) return ValidationProblem(new ValidationProblemDetails(errors));

        var email = InputValidator.NormaliseEmail(request.Email!);
        var studentNumber = request.StudentNumber!.Trim().ToUpperInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email))
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            { ["email"] = new[] { "An account with this e-mail already exists." } }));

        if (await _db.Students.AnyAsync(s => s.StudentNumber == studentNumber))
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            { ["studentNumber"] = new[] { "This student number is already registered." } }));

        var user = new User
        {
            Email = email,
            PasswordHash = _passwordHasher.Hash(
                string.IsNullOrWhiteSpace(request.InitialPassword) ? "Student@12345" : request.InitialPassword!),
            Role = Roles.Student
        };

        var student = new Student
        {
            StudentNumber = studentNumber,
            FullName = request.FullName!.Trim(),
            Department = request.Department!.Trim(),
            Level = request.Level ?? 1,
            Gpa = request.Gpa ?? 0m,
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim(),
            NationalIdEncrypted = _encryption.Encrypt(request.NationalId!.Trim())
        };

        user.Student = student;
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Administrator {Admin} created student {StudentNumber}.",
            User.Identity?.Name, student.StudentNumber);

        return StatusCode(StatusCodes.Status201Created, ToDto(student));
    }

    [HttpPut("students/{id:int}")]
    public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        Add(errors, "fullName", InputValidator.ValidateFullName(request.FullName));
        Add(errors, "department", InputValidator.ValidateDepartment(request.Department));
        Add(errors, "level", InputValidator.ValidateLevel(request.Level));
        Add(errors, "gpa", InputValidator.ValidateGpa(request.Gpa));
        Add(errors, "phone", InputValidator.ValidatePhone(request.Phone));
        Add(errors, "address", InputValidator.ValidateAddress(request.Address));
        if (errors.Count > 0) return ValidationProblem(new ValidationProblemDetails(errors));

        var student = await _db.Students.Include(s => s.User).Include(s => s.Grades)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (student is null) return NotFound(new { message = "Student not found." });

        student.FullName = request.FullName!.Trim();
        student.Department = request.Department!.Trim();
        student.Level = request.Level ?? student.Level;
        student.Gpa = request.Gpa ?? student.Gpa;
        student.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        student.Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim();

        await _db.SaveChangesAsync();
        _logger.LogInformation("Administrator {Admin} updated student {StudentNumber}.",
            User.Identity?.Name, student.StudentNumber);

        return Ok(ToDto(student));
    }

    [HttpDelete("students/{id:int}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await _db.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id);
        if (student is null) return NotFound(new { message = "Student not found." });

        // The account and the profile are deleted together (cascade), grades follow.
        if (student.User is not null) _db.Users.Remove(student.User);
        else _db.Students.Remove(student);

        await _db.SaveChangesAsync();
        _logger.LogInformation("Administrator {Admin} deleted student {StudentNumber}.",
            User.Identity?.Name, student.StudentNumber);

        return NoContent();
    }

    private AdminStudentDto ToDto(Student student) => new(
        student.Id,
        student.UserId,
        student.StudentNumber,
        student.FullName,
        student.User?.Email ?? string.Empty,
        student.Department,
        student.Level,
        student.Gpa,
        student.Phone,
        student.Address,
        // The administrator may manage the record but does not need the full number.
        EncryptionService.Mask(_encryption.Decrypt(student.NationalIdEncrypted)),
        student.CreatedAtUtc,
        student.Grades.Count);

    private static void Add(Dictionary<string, string[]> errors, string field, string? message)
    {
        if (message is not null) errors[field] = new[] { message };
    }
}
