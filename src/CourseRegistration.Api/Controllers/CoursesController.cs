using CourseRegistration.Api.Models;
using CourseRegistration.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourseRegistration.Api.Controllers;

[ApiController]
[Route("api/courses")]
public sealed class CoursesController(ICourseService courseService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CourseSummary>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CourseSummary>>> GetCourses(CancellationToken cancellationToken)
    {
        var courses = await courseService.GetCoursesAsync(cancellationToken);
        return Ok(courses);
    }

    [HttpGet("{courseId:int}/enrollments")]
    [ProducesResponseType(typeof(IReadOnlyList<EnrollmentView>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<EnrollmentView>>> GetCourseEnrollments(
        int courseId, CancellationToken cancellationToken)
    {
        var enrollments = await courseService.GetEnrollmentsAsync(courseId, cancellationToken);
        return enrollments is null ? NotFound() : Ok(enrollments);
    }

    [HttpGet("{courseId:int}/enrollments/{enrollmentId:int}")]
    [ProducesResponseType(typeof(EnrollmentView), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EnrollmentView>> GetEnrollment(
        int courseId, int enrollmentId, CancellationToken cancellationToken)
    {
        var enrollment = await courseService.GetEnrollmentAsync(courseId, enrollmentId, cancellationToken);
        return enrollment is null ? NotFound() : Ok(enrollment);
    }

    [HttpPost("{courseId:int}/enrollments")]
    [ProducesResponseType(typeof(EnrollmentView), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EnrollmentView>> Register(
        int courseId, RegistrationRequest request, CancellationToken cancellationToken)
    {
        var result = await courseService.RegisterAsync(courseId, request.StudentName, cancellationToken);
        if (result.Outcome == RegistrationOutcome.CourseNotFound)
            return NotFound();

        if (result.Outcome != RegistrationOutcome.Created)
        {
            var detail = result.Outcome switch
            {
                RegistrationOutcome.CourseAlreadyStarted => "Курс уже начался. Запись закрыта.",
                RegistrationOutcome.AlreadyRegistered => "Студент уже записан на этот курс.",
                RegistrationOutcome.NoFreePlaces => "Свободных мест не осталось.",
                _ => "Не удалось записать студента."
            };
            return Problem(statusCode: StatusCodes.Status400BadRequest,
                title: "Невозможно записать студента", detail: detail);
        }

        return CreatedAtAction(nameof(GetEnrollment),
            new { courseId, enrollmentId = result.Enrollment!.Id }, result.Enrollment);
    }
}
