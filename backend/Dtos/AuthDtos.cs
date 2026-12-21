namespace SecureStudentPortal.Api.Dtos;

// The API never accepts or returns an EF entity directly.
// Each request has its own small DTO that lists EXACTLY the fields the client may send.
// That is what stops "over-posting": a student cannot send "role":"Admin" or "gpa":4.0
// because those fields simply do not exist on the request object.

public record RegisterRequest(
    string? FullName,
    string? Email,
    string? Password,
    string? ConfirmPassword,
    string? StudentNumber,
    string? NationalId,
    string? Phone);

public record LoginRequest(string? Email, string? Password);

public record AuthResponse(
    string Token,
    DateTime ExpiresAtUtc,
    string Role,
    string DisplayName,
    int? StudentId);
