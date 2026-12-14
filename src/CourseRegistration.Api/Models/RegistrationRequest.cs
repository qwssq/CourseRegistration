using System.ComponentModel.DataAnnotations;

namespace CourseRegistration.Api.Models;

public sealed record RegistrationRequest([Required, MinLength(2), MaxLength(100)] string StudentName);
