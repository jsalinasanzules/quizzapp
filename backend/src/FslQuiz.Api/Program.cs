using FslQuiz.Api.Endpoints;
using FslQuiz.Api.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPersistence(builder.Configuration);

var app = builder.Build();

app.MapHealthEndpoints();

app.Run();

// Exposed so integration tests can reference the application's entry point.
public partial class Program { }
