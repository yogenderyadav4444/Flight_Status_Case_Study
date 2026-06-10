
using FlightStatus.Api.Models;

namespace FlightStatus.Api.Interfaces;

public interface IFlightStatusService
{
    Task<FlightStatusResult> GetFlightStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken = default);
}
