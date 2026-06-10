using FlightStatus.Api.Endpoints;
using FlightStatus.Api.Interfaces;
using FlightStatus.Api.Providers;
using FlightStatus.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddScoped<IFlightStatusProvider, AeroTrackProvider>();

builder.Services.AddScoped<IFlightStatusProvider, QuickFlightProvider>();

builder.Services.AddScoped<IFlightStatusService, FlightStatusService>();

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.UseCors("AllowAngular");

app.UseHttpsRedirection();

app.MapFlightEndpoints();

app.Run();