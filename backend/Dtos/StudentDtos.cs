namespace SecureStudentPortal.Api.Dtos;

public record GradeDto(int Id, string CourseName, int CreditHours, decimal Score, string Semester);

/// <summary>What a student sees about himself. Includes his own national ID.</summary>
public record ProfileDto(
    int Id,
    string StudentNumber,
    string FullName,
    string Email,
    string Department,
    int Level,
    decimal Gpa,
    string? Phone,
    string? Address,
    string NationalId,
    IReadOnlyList<GradeDto> Grades);

/// <summary>
/// Only two fields - the ones the project allows a student to change.
/// Name, e-mail, student number, department, level, GPA and national ID are NOT here.
/// </summary>
public record UpdateProfileRequest(string? Phone, string? Address);

public record ChangePasswordRequest(string? CurrentPassword, string? NewPassword, string? ConfirmPassword);

/// <summary>Row shown in the administrator dashboard. The national ID is masked.</summary>
public record AdminStudentDto(
    int Id,
    int UserId,
    string StudentNumber,
    string FullName,
    string Email,
    string Department,
    int Level,
    decimal Gpa,
    string? Phone,
    string? Address,
    string NationalIdMasked,
    DateTime CreatedAtUtc,
    int GradeCount);

public record CreateStudentRequest(
    string? FullName,
    string? Email,
    string? StudentNumber,
    string? NationalId,
    string? Department,
    int? Level,
    decimal? Gpa,
    string? Phone,
    string? Address,
    string? InitialPassword);

public record UpdateStudentRequest(
    string? FullName,
    string? Department,
    int? Level,
    decimal? Gpa,
    string? Phone,
    string? Address);

public record PagedResult<T>(IReadOnlyList<T> Items, int Total);
