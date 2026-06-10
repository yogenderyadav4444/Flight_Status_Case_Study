
using FlightStatus.Api.Interfaces;

namespace FlightStatus.Api.Endpoints;

public static class FlightEndpoints
{
    public static void MapFlightEndpoints(this WebApplication app)
    {
        app.MapGet("/flights/status",
            async (
                string flightNumber,
                DateOnly date,
                IFlightStatusService service,
                CancellationToken cancellationToken) =>
            {
                if (string.IsNullOrWhiteSpace(flightNumber))
                    return Results.BadRequest("Flight number is required");

                var result = await service.GetFlightStatusAsync(
                    flightNumber,
                    date,
                    cancellationToken);

                return Results.Ok(result);
            });
    }
}
