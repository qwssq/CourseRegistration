namespace CourseRegistration.Api.Models;

public sealed class Enrollment
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    public required string StudentName { get; set; }
    public DateTime RegisteredAt { get; set; }
}
