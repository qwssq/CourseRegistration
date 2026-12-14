using CourseRegistration.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistration.Api.Data;

public sealed class CoursesDbContext(DbContextOptions<CoursesDbContext> options) : DbContext(options)
{
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>().Property(course => course.Name).HasMaxLength(120).IsRequired();
        modelBuilder.Entity<Course>().HasMany(course => course.Enrollments)
            .WithOne(enrollment => enrollment.Course).HasForeignKey(enrollment => enrollment.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Enrollment>().Property(enrollment => enrollment.StudentName).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<Enrollment>().HasIndex(enrollment => new { enrollment.CourseId, enrollment.StudentName });
    }
}
