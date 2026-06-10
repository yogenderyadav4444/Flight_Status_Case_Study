
namespace FlightStatus.Api.Models;

public class FlightStatusResult
{
    public string FlightNumber { get; set; } = default!;
    public UnifiedFlightStatus Status { get; set; }
    public string? Gate { get; set; }
    public string? Terminal { get; set; }
    public string? DelayReason { get; set; }
    public DateTime LastUpdatedUtc { get; set; }
    public string Provider { get; set; } = default!;
    public string Message { get; set; } = default!;
}
