
namespace FlightStatus.Api.Models;

public class ProviderFlightStatusResult
{
    public string FlightNumber { get; set; } = default!;
    public string ProviderStatus { get; set; } = default!;
    public string? Gate { get; set; }
    public string? Terminal { get; set; }
    public string? DelayReason { get; set; }
    public DateTime LastUpdatedUtc { get; set; }
    public string Provider { get; set; } = default!;
}
