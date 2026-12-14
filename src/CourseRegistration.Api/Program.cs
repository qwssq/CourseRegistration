using CourseRegistration.Api.Data;
using CourseRegistration.Api.Models;
using CourseRegistration.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<CoursesDbContext>(options => options.UseInMemoryDatabase("CoursesDb"));
builder.Services.AddScoped<ICourseService, CourseService>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CoursesDbContext>();
    if (!await db.Courses.AnyAsync(app.Lifetime.ApplicationStopping))
    {
        db.Courses.AddRange(
            new Course { Name = "Основы C#", StartDate = DateTime.UtcNow.AddDays(14), Capacity = 3 },
            new Course { Name = "ASP.NET Core", StartDate = DateTime.UtcNow.AddDays(30), Capacity = 2 },
            new Course { Name = "Введение в SQL", StartDate = DateTime.UtcNow.AddDays(-2), Capacity = 4 });
        await db.SaveChangesAsync(app.Lifetime.ApplicationStopping);
    }
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();

public partial class Program { }
