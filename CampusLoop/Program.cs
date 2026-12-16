var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 1. Simple route
app.MapGet("/", () => "Welcome to Routing Demo");

// 2. Route parameter
app.MapGet("/hello/{name}", (string name) => $"Hello, {name}!");

// 3. Constraint: id must be a number
app.MapGet("/student/{id:int}", (int id) => $"Student ID: {id}");

// 4. Optional parameter
app.MapGet("/city/{city?}", (string? city) => $"City: {city ?? "not given"}");

// 5. Default value
app.MapGet("/course/{course=BCA}", (string course) => $"Course: {course}");

// 6. Multiple parameters
app.MapGet("/add/{a:int}/{b:int}", (int a, int b) => $"Sum = {a + b}");

app.Run();