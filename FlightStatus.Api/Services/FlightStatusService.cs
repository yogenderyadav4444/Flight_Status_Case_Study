
using FlightStatus.Api.Interfaces;
using FlightStatus.Api.Models;

namespace FlightStatus.Api.Services;

public class FlightStatusService : IFlightStatusService
{
    private readonly IEnumerable<IFlightStatusProvider> _providers;

    public FlightStatusService(IEnumerable<IFlightStatusProvider> providers)
    {
        _providers = providers;
    }

    public async Task<FlightStatusResult> GetFlightStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var tasks = _providers.Select(x =>
            x.GetStatusAsync(flightNumber, date, cancellationToken));

        var responses = (await Task.WhenAll(tasks))
            .Where(x => x != null)
            .ToList();

        if (!responses.Any())
        {
            return new FlightStatusResult
            {
                FlightNumber = flightNumber,
                Status = UnifiedFlightStatus.Unknown,
                Message = "No provider response"
            };
        }

        var latest = responses
            .OrderByDescending(x => x!.LastUpdatedUtc)
            .First()!;

        return new FlightStatusResult
        {
            FlightNumber = latest.FlightNumber,
            Status = latest.ProviderStatus == "LATE"
                ? UnifiedFlightStatus.Delayed
                : UnifiedFlightStatus.OnTime,
            Gate = latest.Gate,
            Terminal = latest.Terminal,
            DelayReason = latest.DelayReason,
            LastUpdatedUtc = latest.LastUpdatedUtc,
            Provider = latest.Provider,
            Message = "Success"
        };
    }
}
