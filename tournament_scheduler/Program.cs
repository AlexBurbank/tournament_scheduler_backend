using tournament_scheduler.DatabaseLayer;
using tournament_scheduler.Interfaces;
using tournament_scheduler.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<IDb, Db>();


builder.Services.AddScoped<IRandomGenerator, RandomGenerator>();
builder.Services.AddScoped<IGame_helper_service, Game_helper_service>();
builder.Services.AddScoped<IGames_service, Games_service>();

builder.Services.AddScoped<ISchedule_creation_services, Schedule_creation_services>();

builder.Services.AddScoped<IValidation_services, Validation_services>();

builder.Services.AddScoped<IVenueHelperService, VenueHelperService>();
builder.Services.AddScoped<IVenue_services, Venue_services>();

builder.Services.AddScoped<ITeam_distributor_helper_service, Team_distributor_helper_service>();
builder.Services.AddScoped<ITeam_distributor_service, Team_distributor_service>();

builder.Services.AddScoped<ISchedule_populator_service, Schedule_populator_service>();

builder.Services.AddScoped<ITournament_scheduler_services, Tournament_scheduler_services>();
builder.Services.AddScoped<Iteam_services, team_services>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
