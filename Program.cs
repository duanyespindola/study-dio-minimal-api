var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Ok("Seja bem vindo ao projeto Minimal API") );

app.Run();
