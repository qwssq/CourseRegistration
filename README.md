# Запись на учебные курсы — вариант 4

Простой ASP.NET Core Web API на .NET 8. Данные хранятся через EF Core InMemory и загружаются заново при старте приложения.

## Запуск

Из папки `CourseRegistration`:

```powershell
dotnet restore
dotnet run --project src/CourseRegistration.Api
```

Swagger UI: `http://localhost:5000/swagger` или адрес, который покажет `dotnet run`.
Главная страница каталога: `http://localhost:5000/`.

## API

- `GET /api/courses` — курсы, занятые и свободные места.
- `GET /api/courses/{courseId}/enrollments` — список записей на курс.
- `GET /api/courses/{courseId}/enrollments/{enrollmentId}` — одна запись.
- `POST /api/courses/{courseId}/enrollments` — запись студента.

Пример тела POST:

```json
{ "studentName": "Анна Иванова" }
```

При успехе POST возвращает `201 Created` и `Location`. Для несуществующего курса возвращается `404`; если курс уже начался, студент записан повторно или мест нет — `400` с `ProblemDetails`.

Количество мест каждый раз считается по строкам записей в базе. При регистрации проверяются существование курса, дата начала, повторная запись и вместимость.

## Тесты

В проект включены два xUnit-теста: успешная запись и отказ при отсутствии свободных мест.

```powershell
dotnet test
```
