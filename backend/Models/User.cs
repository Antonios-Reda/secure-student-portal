namespace SecureStudentPortal.Api.Models;

/// <summary>
/// Login account. One row per person who can sign in.
/// The password is NEVER stored here in clear text - only its bcrypt hash.
/// </summary>
public class User
{
    public int Id { get; set; }

    /// <summary>Normalised (lower-case) e-mail. Unique index in the database.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>bcrypt hash, for example "$2a$12$...".</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>"Student" or "Admin". See <see cref="Roles"/>.</summary>
    public string Role { get; set; } = Roles.Student;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public Student? Student { get; set; }
}

public static class Roles
{
    public const string Student = "Student";
    public const string Admin = "Admin";
}
