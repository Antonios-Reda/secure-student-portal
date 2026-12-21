namespace SecureStudentPortal.Api.Models;

/// <summary>
/// Student record. Only the fields a student is allowed to change live in the
/// "editable" section at the bottom - everything else is admin-only.
/// </summary>
public class Student
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    /// <summary>University student number, format STU-2024-001. Unique index.</summary>
    public string StudentNumber { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public int Level { get; set; } = 1;

    public decimal Gpa { get; set; }

    // ----- Fields a student may update themselves -----
    public string? Phone { get; set; }
    public string? Address { get; set; }

    // ----- Sensitive field, encrypted at rest with AES-256-GCM -----
    /// <summary>
    /// Base64 of [12-byte nonce][ciphertext][16-byte tag].
    /// The plain national ID never touches the database.
    /// </summary>
    public string NationalIdEncrypted { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<Grade> Grades { get; set; } = new();
}
