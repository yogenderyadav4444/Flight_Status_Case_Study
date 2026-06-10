
using FlightStatus.Api.Models;

namespace FlightStatus.Api.Interfaces;

public interface IFlightStatusProvider
{
    Task<ProviderFlightStatusResult?> GetStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken = default);
}
