using Microsoft.EntityFrameworkCore;
using SecureStudentPortal.Api.Models;

namespace SecureStudentPortal.Api.Data;

/// <summary>
/// The whole database model of the project: three small tables.
/// Users -> Students -> Grades.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Grade> Grades => Set<Grade>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Email).HasMaxLength(256).IsRequired();
            entity.HasIndex(u => u.Email).IsUnique();          // one account per e-mail
            entity.Property(u => u.PasswordHash).HasMaxLength(256).IsRequired();
            entity.Property(u => u.Role).HasMaxLength(16).IsRequired();
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.StudentNumber).HasMaxLength(32).IsRequired();
            entity.HasIndex(s => s.StudentNumber).IsUnique();
            entity.HasIndex(s => s.UserId).IsUnique();          // one student profile per account
            entity.Property(s => s.FullName).HasMaxLength(128).IsRequired();
            entity.Property(s => s.Department).HasMaxLength(64);
            entity.Property(s => s.Phone).HasMaxLength(20);
            entity.Property(s => s.Address).HasMaxLength(256);
            entity.Property(s => s.Gpa).HasPrecision(3, 2);
            // 12-byte nonce + 14-char ID + 16-byte tag, base64 encoded
            entity.Property(s => s.NationalIdEncrypted).HasMaxLength(512).IsRequired();

            entity.HasOne(s => s.User)
                  .WithOne(u => u.Student)
                  .HasForeignKey<Student>(s => s.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(g => g.Id);
            entity.Property(g => g.CourseName).HasMaxLength(96).IsRequired();
            entity.Property(g => g.Semester).HasMaxLength(32);
            entity.Property(g => g.Score).HasPrecision(5, 2);

            entity.HasOne(g => g.Student)
                  .WithMany(s => s.Grades)
                  .HasForeignKey(g => g.StudentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        base.OnModelCreating(modelBuilder);
    }
}
