namespace SecureStudentPortal.Api.Models;

/// <summary>One course result. Read-only for students, managed by the administrator.</summary>
public class Grade
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student? Student { get; set; }

    public string CourseName { get; set; } = string.Empty;

    public int CreditHours { get; set; } = 3;

    public decimal Score { get; set; }

    public string Semester { get; set; } = string.Empty;
}
