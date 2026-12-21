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
/// Everything a signed-in STUDENT may do with his own record.
/// The student id comes from the token, never from the URL - so a student
/// cannot ask for someone else's profile by changing a number.
/// </summary>
[ApiController]
[Authorize(Roles = Roles.Student)]
[Route("api/profile")]
public class ProfileController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly EncryptionService _encryption;
    private readonly PasswordHasher _passwordHasher;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(AppDbContext db, EncryptionService encryption, PasswordHasher passwordHasher,
        ILogger<ProfileController> logger)
    {
        _db = db;
        _encryption = encryption;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var studentId = CurrentStudentId();
        if (studentId is null) return Unauthorized();

        var student = await _db.Students
            .Include(s => s.User)
            .Include(s => s.Grades)
            .FirstOrDefaultAsync(s => s.Id == studentId);

        if (student is null) return NotFound(new { message = "Profile not found." });

        return Ok(ToProfile(student));
    }

    /// <summary>Updates the two fields a student is allowed to change.</summary>
    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var studentId = CurrentStudentId();
        if (studentId is null) return Unauthorized();

        var errors = new Dictionary<string, string[]>();
        var phoneError = InputValidator.ValidatePhone(request.Phone);
        var addressError = InputValidator.ValidateAddress(request.Address);
        if (phoneError is not null) errors["phone"] = new[] { phoneError };
        if (addressError is not null) errors["address"] = new[] { addressError };
        if (errors.Count > 0) return ValidationProblem(new ValidationProblemDetails(errors));

        var student = await _db.Students.Include(s => s.User).Include(s => s.Grades)
            .FirstOrDefaultAsync(s => s.Id == studentId);
        if (student is null) return NotFound(new { message = "Profile not found." });

        // Only these two assignments exist - a request cannot touch the GPA or the role.
        student.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        student.Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim();

        await _db.SaveChangesAsync();
        _logger.LogInformation("Student {StudentNumber} updated his contact details.", student.StudentNumber);

        return Ok(ToProfile(student));
    }

    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var studentId = CurrentStudentId();
        if (studentId is null) return Unauthorized();

        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrEmpty(request.CurrentPassword))
            errors["currentPassword"] = new[] { "Enter your current password." };
        var newPasswordError = InputValidator.ValidatePassword(request.NewPassword);
        if (newPasswordError is not null) errors["newPassword"] = new[] { newPasswordError };
        if (request.NewPassword != request.ConfirmPassword)
            errors["confirmPassword"] = new[] { "The two passwords do not match." };
        if (errors.Count > 0) return ValidationProblem(new ValidationProblemDetails(errors));

        var student = await _db.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == studentId);
        if (student?.User is null) return NotFound(new { message = "Profile not found." });

        if (!_passwordHasher.Verify(request.CurrentPassword!, student.User.PasswordHash))
            return BadRequest(new { message = "Your current password is not correct." });

        student.User.PasswordHash = _passwordHasher.Hash(request.NewPassword!);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Student {StudentNumber} changed his password.", student.StudentNumber);

        return NoContent();
    }

    [HttpGet("grades")]
    public async Task<IActionResult> GetGrades()
    {
        var studentId = CurrentStudentId();
        if (studentId is null) return Unauthorized();

        var grades = await _db.Grades
            .Where(g => g.StudentId == studentId)
            .OrderBy(g => g.CourseName)
            .Select(g => new GradeDto(g.Id, g.CourseName, g.CreditHours, g.Score, g.Semester))
            .ToListAsync();

        return Ok(grades);
    }

    private int? CurrentStudentId() =>
        int.TryParse(User.FindFirst("studentId")?.Value, out var id) ? id : null;

    private ProfileDto ToProfile(Student student) => new(
        student.Id,
        student.StudentNumber,
        student.FullName,
        student.User?.Email ?? string.Empty,
        student.Department,
        student.Level,
        student.Gpa,
        student.Phone,
        student.Address,
        // The owner is allowed to see his own national ID, so we decrypt it here.
        _encryption.Decrypt(student.NationalIdEncrypted),
        student.Grades
            .OrderBy(g => g.CourseName)
            .Select(g => new GradeDto(g.Id, g.CourseName, g.CreditHours, g.Score, g.Semester))
            .ToList());
}
