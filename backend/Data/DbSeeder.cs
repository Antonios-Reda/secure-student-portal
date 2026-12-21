using SecureStudentPortal.Api.Models;
using SecureStudentPortal.Api.Services;

namespace SecureStudentPortal.Api.Data;

/// <summary>
/// Fills an empty database with the administrator account and the six project
/// members so the dashboard is not empty when the project is demonstrated.
/// It runs only when the Users table is empty, so it never duplicates data.
/// </summary>
public static class DbSeeder
{
    public const string AdminEmail = "admin@portal.local";
    public const string AdminPassword = "Admin@12345";
    public const string StudentPassword = "Student@12345";

    public static void Seed(AppDbContext db, PasswordHasher passwordHasher, EncryptionService encryption)
    {
        if (db.Users.Any())
            return;

        db.Users.Add(new User
        {
            Email = AdminEmail,
            PasswordHash = passwordHasher.Hash(AdminPassword),
            Role = Roles.Admin
        });

        var people = new (string Number, string Name, string Email, string Department, int Level, decimal Gpa, string Phone, string NationalId)[]
        {
            ("STU-2026-001", "Antonios Reda",            "antonios.reda@student.local",   "Computer Science", 4, 3.62m, "01012345678", "30401011234567"),
            ("STU-2026-002", "Abanoub Ibrahim",          "abanoub.ibrahim@student.local", "Computer Science", 4, 3.41m, "01112345679", "30402021234568"),
            ("STU-2026-003", "Hussein Taha",             "hussein.taha@student.local",    "Information Systems", 4, 3.18m, "01212345670", "30403031234569"),
            ("STU-2026-004", "Abdelrahman El-Sayed",     "abdelrahman.elsayed@student.local", "Computer Science", 4, 3.05m, "01512345671", "30404041234560"),
            ("STU-2026-005", "Ahmed Abdelmoneim",        "ahmed.abdelmoneim@student.local", "Software Engineering", 4, 3.55m, "01012345672", "30405051234561"),
            ("STU-2026-006", "Mina Romany",              "mina.romany@student.local",     "Information Systems", 4, 3.27m, "01112345673", "30406061234562")
        };

        var courses = new (string Name, int Hours, string Semester)[]
        {
            ("Software Security", 3, "Fall 2026"),
            ("Database Systems", 3, "Fall 2026"),
            ("Web Development", 4, "Fall 2026"),
            ("Operating Systems", 3, "Spring 2026"),
            ("Computer Networks", 3, "Spring 2026")
        };

        var scores = new decimal[] { 92m, 85m, 78m, 88m, 81m };

        var index = 0;
        foreach (var person in people)
        {
            var user = new User
            {
                Email = person.Email,
                PasswordHash = passwordHasher.Hash(StudentPassword),
                Role = Roles.Student
            };

            var student = new Student
            {
                StudentNumber = person.Number,
                FullName = person.Name,
                Department = person.Department,
                Level = person.Level,
                Gpa = person.Gpa,
                Phone = person.Phone,
                Address = "Cairo, Egypt",
                NationalIdEncrypted = encryption.Encrypt(person.NationalId)
            };

            for (var i = 0; i < courses.Length; i++)
            {
                student.Grades.Add(new Grade
                {
                    CourseName = courses[i].Name,
                    CreditHours = courses[i].Hours,
                    Semester = courses[i].Semester,
                    Score = Math.Max(50m, Math.Min(100m, scores[i] - index * 2))
                });
            }

            user.Student = student;
            db.Users.Add(user);
            index++;
        }

        db.SaveChanges();
    }
}
