
using FlightStatus.Api.Interfaces;
using FlightStatus.Api.Models;

namespace FlightStatus.Api.Providers;

public class AeroTrackProvider : IFlightStatusProvider
{
    public async Task<ProviderFlightStatusResult?> GetStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        await Task.Delay(100, cancellationToken);

        if (flightNumber != "AI101")
            return null;

        return new ProviderFlightStatusResult
        {
            FlightNumber = flightNumber,
            ProviderStatus = "ON_SCHEDULE",
            Gate = "A12",
            Terminal = "T1",
            DelayReason = null,
            LastUpdatedUtc = DateTime.UtcNow,
            Provider = "AeroTrack"
        };
    }
}
