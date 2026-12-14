namespace CourseRegistration.Api.Models;

public sealed class Course
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateTime StartDate { get; set; }
    public int Capacity { get; set; }
    public List<Enrollment> Enrollments { get; set; } = [];
}
