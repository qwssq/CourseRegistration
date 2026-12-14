using CourseRegistration.Api.Data;
using CourseRegistration.Api.Models;
using CourseRegistration.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CourseRegistration.Api.Tests;

public sealed class CourseServiceTests
{
    [Fact]
    public async Task RegisterAsync_CreatesEnrollmentWhenPlaceIsAvailable()
    {
        await using var db = CreateDatabase();
        db.Courses.Add(new Course { Id = 1, Name = "Тестовый курс", StartDate = DateTime.UtcNow.AddDays(5), Capacity = 2 });
        await db.SaveChangesAsync();
        var service = new CourseService(db);

        var result = await service.RegisterAsync(1, "Анна", CancellationToken.None);

        Assert.Equal(RegistrationOutcome.Created, result.Outcome);
        Assert.NotNull(result.Enrollment);
        Assert.Equal(1, await db.Enrollments.CountAsync());
    }

    [Fact]
    public async Task RegisterAsync_RejectsWhenCourseHasNoFreePlaces()
    {
        await using var db = CreateDatabase();
        var course = new Course { Id = 1, Name = "Заполненный курс", StartDate = DateTime.UtcNow.AddDays(5), Capacity = 1 };
        db.Courses.Add(course);
        db.Enrollments.Add(new Enrollment
        {
            Id = 1, CourseId = 1, StudentName = "Уже записан", RegisteredAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        var service = new CourseService(db);

        var result = await service.RegisterAsync(1, "Новый студент", CancellationToken.None);

        Assert.Equal(RegistrationOutcome.NoFreePlaces, result.Outcome);
        Assert.Equal(1, await db.Enrollments.CountAsync());
    }

    private static CoursesDbContext CreateDatabase()
    {
        var options = new DbContextOptionsBuilder<CoursesDbContext>()
            .UseInMemoryDatabase($"Courses-{Guid.NewGuid()}")
            .Options;
        return new CoursesDbContext(options);
    }
}
