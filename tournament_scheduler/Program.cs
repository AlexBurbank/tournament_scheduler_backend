using tournament_scheduler.DatabaseLayer;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<ITournament_scheduler_services, Tournament_scheduler_services>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
