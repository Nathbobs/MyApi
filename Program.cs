var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//route endpoint
app.MapGet("/", () => "Welcome to my API!");


//parameter
app.MapGet("/hello/{name}", (string name) => $"Hello, {name}!");

//JSON response
app.MapGet("/time", () => new {
    CurrentTime = DateTime.UtcNow,Message = "Server Time in UTC"});

app.Run();
