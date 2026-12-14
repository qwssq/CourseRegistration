namespace CourseRegistration.Api.Models;

public sealed record CourseSummary(int Id, string Name, DateTime StartDate, int Capacity, int EnrolledCount, int FreePlaces);
public sealed record EnrollmentView(int Id, int CourseId, string StudentName, DateTime RegisteredAt);
public sealed record RegistrationResult(RegistrationOutcome Outcome, EnrollmentView? Enrollment = null);

public enum RegistrationOutcome
{
    Created,
    CourseNotFound,
    CourseAlreadyStarted,
    AlreadyRegistered,
    NoFreePlaces
}
