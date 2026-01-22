WebApplication app = WebApplication.Create(args);

List<Teacher> teachers = [
    new() {Name = "Micke", Subject = "Prg", Wage = 51000},
    new() {Name = "Martin", Subject = "Dig", Wage = 5},
    new() {Name = "Karim", Subject = "AI", Wage = -3},
];

app.MapGet("/", Hello);
app.MapGet("/sandor", Sandor);
app.MapGet("/Teacher", GimmeTeacher);
app.MapGet("/teacher/{n}", GimmeOneTeacher);

app.Run();

List<Teacher> GimmeTeacher()
{
    return teachers;
}

IResult GimmeOneTeacher(int n)
{
    if (n < 0 || n >= teachers.Count)
    {
        return Results.NotFound();
    }

    return Results.Ok(teachers[n]);
}

static string Hello()
{
    return "Hello";
}

static string Sandor()
{
    return "Good Boy";
}