
using FlightStatus.Api.Interfaces;
using FlightStatus.Api.Models;

namespace FlightStatus.Api.Providers;

public class QuickFlightProvider : IFlightStatusProvider
{
    public async Task<ProviderFlightStatusResult?> GetStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        await Task.Delay(50, cancellationToken);

        if (flightNumber != "AI101")
            return null;

        return new ProviderFlightStatusResult
        {
            FlightNumber = flightNumber,
            ProviderStatus = "LATE",
            LastUpdatedUtc = DateTime.UtcNow.AddMinutes(-10),
            Provider = "QuickFlight"
        };
    }
}
