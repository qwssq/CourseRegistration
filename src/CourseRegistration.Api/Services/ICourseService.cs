using CourseRegistration.Api.Models;

namespace CourseRegistration.Api.Services;

public interface ICourseService
{
    Task<IReadOnlyList<CourseSummary>> GetCoursesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<EnrollmentView>?> GetEnrollmentsAsync(int courseId, CancellationToken cancellationToken);
    Task<EnrollmentView?> GetEnrollmentAsync(int courseId, int enrollmentId, CancellationToken cancellationToken);
    Task<RegistrationResult> RegisterAsync(int courseId, string studentName, CancellationToken cancellationToken);
}
