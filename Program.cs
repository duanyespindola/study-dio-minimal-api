using Microsoft.EntityFrameworkCore;
using MinimalApi.Infra.Database;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DatabaseContext>(options=>
{
    string connectionString = builder.Configuration.GetConnectionString("mysql")
                    ?? throw new InvalidOperationException("Connection string 'mysql' not found in configuration.");
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

var app = builder.Build();

app.MapGet("/", () => Results.Ok("Seja bem vindo ao projeto Minimal API") );

app.Run();
