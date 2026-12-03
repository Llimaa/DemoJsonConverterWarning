using DemoJsonConverterWarning.Net10;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost("/people", ([FromBody] IEnumerable<People> people) =>
{
    return Results.Ok(people);
});

app.Run();
