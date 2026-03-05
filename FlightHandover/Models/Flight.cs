using System.Text.Json.Serialization;

namespace FlightHandover.Models;

public class Flight
{
    public string Callsign { get; set; } = string.Empty;
    public string OriginCountry { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public double? Altitude { get; set; }
    public double? Velocity { get; set; }
    public bool OnGround { get; set; }
    public long LastContact { get; set; }
    public string Status { get; set; } = string.Empty;

    // BUG (Minor #2): Should be DateTimeOffset, not DateTime - causes timezone issues
    public DateTime LastSeen => DateTime.UnixEpoch.AddSeconds(LastContact);
}

public class FlightAlert
{
    public int Id { get; set; }
    public string Callsign { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public AlertSeverity Severity { get; set; }
    public bool Dismissed { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AlertSeverity
{
    Info,
    Warning,
    Critical
}
