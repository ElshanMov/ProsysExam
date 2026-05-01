using ImtahanProqrami.Models;
using Microsoft.EntityFrameworkCore;

namespace ImtahanProqrami.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Exam> Exams => Set<Exam>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Subject>(entity =>
        {
            entity.ToTable("Dersler");
            entity.HasKey(s => s.Code);
            entity.Property(s => s.Code).HasColumnType("char(3)");
            entity.Property(s => s.Name).HasMaxLength(30);
            entity.Property(s => s.TeacherFirstName).HasMaxLength(20);
            entity.Property(s => s.TeacherLastName).HasMaxLength(20);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Sagirdler");
            entity.HasKey(s => s.Number);
            entity.Property(s => s.Number).ValueGeneratedNever();
            entity.Property(s => s.FirstName).HasMaxLength(30);
            entity.Property(s => s.LastName).HasMaxLength(30);
        });

        modelBuilder.Entity<Exam>(entity =>
        {
            entity.ToTable("Imtahanlar");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SubjectCode).HasColumnType("char(3)");
            entity.Property(e => e.ExamDate).HasColumnType("date");

            entity.HasOne(e => e.Subject)
                  .WithMany(s => s.Exams)
                  .HasForeignKey(e => e.SubjectCode)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Student)
                  .WithMany(s => s.Exams)
                  .HasForeignKey(e => e.StudentNumber)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.SubjectCode, e.StudentNumber, e.ExamDate }).IsUnique();
        });
    }
}
