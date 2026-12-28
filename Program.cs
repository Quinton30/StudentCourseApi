var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// This lab stores course data in memory. All sample courses and instructors are fictional.
var courses = new List<Course>
{
    new(1, "CMPS101", "Introduction to Programming", 3, "Professor Rivera"),
    new(2, "CMPS205", "Data Structures", 3, "Professor Chen"),
    new(3, "CMPS310", "Database Systems", 3, "Professor Patel"),
    new(4, "CMPS360", "Web Programming", 3, "Professor Smith"),
    new(5, "CMPS460", "Mobile Application Development", 3, "Professor Brooks")
};
int nextId = 6;
object gate = new();

// Serves wwwroot/index.html at the same origin as the API.
app.UseDefaultFiles();
app.UseStaticFiles();

// GET all courses and GET one selected by its ID.
app.MapGet("/api/courses", () =>
{
    lock (gate)
        return Results.Ok(courses.ToArray());
});
app.MapGet("/api/courses/{id:int}", IResult (int id) =>
{
    lock (gate)
    {
        var course = courses.FirstOrDefault(c => c.Id == id);
        return course is null
            ? Results.NotFound(new { error = "Course not found." })
            : Results.Ok(course);
    }
});

// POST creates a new course and returns the resource location.
app.MapPost("/api/courses", IResult (CourseRequest request) =>
{
    var error = Validate(request);
    if (error is not null) return Results.BadRequest(new { error });
    lock (gate)
    {
        var course = ToCourse(nextId++, request);
        courses.Add(course);
        return Results.Created($"/api/courses/{course.Id}", course);
    }
});

// PUT replaces the existing fields while preserving the course ID.
app.MapPut("/api/courses/{id:int}", IResult (int id, CourseRequest request) =>
{
    lock (gate)
    {
        int index = courses.FindIndex(c => c.Id == id);
        if (index < 0) return Results.NotFound(new { error = "Course not found." });
        var error = Validate(request);
        if (error is not null) return Results.BadRequest(new { error });
        var updated = ToCourse(id, request);
        courses[index] = updated;
        return Results.Ok(updated);
    }
});

// DELETE removes the course and returns 204 with no response body.
app.MapDelete("/api/courses/{id:int}", IResult (int id) =>
{
    lock (gate)
    {
        int index = courses.FindIndex(c => c.Id == id);
        if (index < 0) return Results.NotFound(new { error = "Course not found." });
        courses.RemoveAt(index);
        return Results.NoContent();
    }
});

app.Run();

static string? Validate(CourseRequest course)
{
    if (string.IsNullOrWhiteSpace(course.Code)) return "Course code is required.";
    if (string.IsNullOrWhiteSpace(course.Title)) return "Course title is required.";
    if (string.IsNullOrWhiteSpace(course.Instructor)) return "Instructor is required.";
    if (course.Credits is < 1 or > 6) return "Credits must be between 1 and 6.";
    return null;
}

static Course ToCourse(int id, CourseRequest request) =>
    new(id, request.Code!.Trim(), request.Title!.Trim(), request.Credits, request.Instructor!.Trim());

record Course(int Id, string Code, string Title, int Credits, string Instructor);
record CourseRequest(string? Code, string? Title, int Credits, string? Instructor);
