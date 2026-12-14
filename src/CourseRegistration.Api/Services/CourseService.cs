using CourseRegistration.Api.Data;
using CourseRegistration.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistration.Api.Services;

public sealed class CourseService(CoursesDbContext db) : ICourseService
{
    public async Task<IReadOnlyList<CourseSummary>> GetCoursesAsync(CancellationToken cancellationToken)
    {
        var rows = await db.Courses.AsNoTracking()
            .OrderBy(course => course.StartDate)
            .Select(course => new
            {
                course.Id,
                course.Name,
                course.StartDate,
                course.Capacity,
                Enrolled = course.Enrollments.Count
            })
            .ToListAsync(cancellationToken);

        return rows.Select(course => new CourseSummary(course.Id, course.Name, course.StartDate,
            course.Capacity, course.Enrolled, Math.Max(0, course.Capacity - course.Enrolled))).ToList();
    }

    public async Task<IReadOnlyList<EnrollmentView>?> GetEnrollmentsAsync(int courseId, CancellationToken cancellationToken)
    {
        if (!await db.Courses.AnyAsync(course => course.Id == courseId, cancellationToken))
            return null;

        return await db.Enrollments.AsNoTracking()
            .Where(enrollment => enrollment.CourseId == courseId)
            .OrderBy(enrollment => enrollment.RegisteredAt)
            .Select(enrollment => new EnrollmentView(enrollment.Id, enrollment.CourseId,
                enrollment.StudentName, enrollment.RegisteredAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<EnrollmentView?> GetEnrollmentAsync(int courseId, int enrollmentId, CancellationToken cancellationToken)
    {
        return await db.Enrollments.AsNoTracking()
            .Where(enrollment => enrollment.CourseId == courseId && enrollment.Id == enrollmentId)
            .Select(enrollment => new EnrollmentView(enrollment.Id, enrollment.CourseId,
                enrollment.StudentName, enrollment.RegisteredAt))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<RegistrationResult> RegisterAsync(int courseId, string studentName, CancellationToken cancellationToken)
    {
        var course = await db.Courses.SingleOrDefaultAsync(item => item.Id == courseId, cancellationToken);
        if (course is null)
            return new RegistrationResult(RegistrationOutcome.CourseNotFound);

        if (course.StartDate <= DateTime.UtcNow)
            return new RegistrationResult(RegistrationOutcome.CourseAlreadyStarted);

        var normalizedName = studentName.Trim();
        var sameCourseEnrollments = await db.Enrollments
            .Where(item => item.CourseId == courseId)
            .Select(item => item.StudentName)
            .ToListAsync(cancellationToken);
        if (sameCourseEnrollments.Contains(normalizedName, StringComparer.OrdinalIgnoreCase))
            return new RegistrationResult(RegistrationOutcome.AlreadyRegistered);

        // Capacity is derived from enrollment rows at request time, never from a cached counter.
        var enrolledCount = await db.Enrollments.CountAsync(item => item.CourseId == courseId, cancellationToken);
        if (enrolledCount >= course.Capacity)
            return new RegistrationResult(RegistrationOutcome.NoFreePlaces);

        var enrollment = new Enrollment
        {
            CourseId = courseId,
            StudentName = normalizedName,
            RegisteredAt = DateTime.UtcNow
        };
        db.Enrollments.Add(enrollment);
        await db.SaveChangesAsync(cancellationToken);

        return new RegistrationResult(RegistrationOutcome.Created,
            new EnrollmentView(enrollment.Id, enrollment.CourseId, enrollment.StudentName, enrollment.RegisteredAt));
    }
}
