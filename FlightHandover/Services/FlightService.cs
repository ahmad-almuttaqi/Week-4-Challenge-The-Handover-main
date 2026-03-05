using System.Text.Json;
using FlightHandover.Models;

namespace FlightHandover.Services;

public class FlightService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<FlightService> _logger;

    // OpenSky bounding box for Australia
    private const double LAT_MIN = -44.0;
    private const double LAT_MAX = -10.0;
    private const double LON_MIN = 112.0;
    private const double LON_MAX = 154.0;

    public FlightService(HttpClient httpClient, ILogger<FlightService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        // ensure base address ends with slash so relative paths combine correctly
        _httpClient.BaseAddress = new Uri("https://opensky-network.org/api/");
    }

    public async Task<IEnumerable<Flight>> GetFlightsAsync()
    {
        var url = $"states/all?lamin={LAT_MIN}&lomin={LON_MIN}&lamax={LAT_MAX}&lomax={LON_MAX}";
        try
        {
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return ParseFlights(json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch flights from OpenSky");
            // don't swallow: propagate so callers can react (results in 500 in minimal API)
            throw;
        }
    }

    public async Task<IEnumerable<Flight>> SearchByOriginAsync(string? origin)
    {
        var allFlights = await GetFlightsAsync();

        if (string.IsNullOrEmpty(origin))
            return allFlights;

        // perform case-insensitive comparison
        return allFlights.Where(f => string.Equals(f.OriginCountry, origin, StringComparison.OrdinalIgnoreCase));
    }

    private IEnumerable<Flight> ParseFlights(string json)
    {
        var flights = new List<Flight>();

        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (!root.TryGetProperty("states", out var states) || states.ValueKind == JsonValueKind.Null)
                return flights;

            foreach (var state in states.EnumerateArray())
            {
                var arr = state.EnumerateArray().ToList();
                if (arr.Count < 17) continue;

                var flight = new Flight
                {
                    Callsign = arr[1].GetString()?.Trim() ?? "UNKNOWN",
                    OriginCountry = arr[2].GetString() ?? string.Empty,
                    LastContact = arr[4].ValueKind != JsonValueKind.Null ? arr[4].GetInt64() : 0,
                    Latitude = arr[6].ValueKind != JsonValueKind.Null ? arr[6].GetDouble() : null,
                    Longitude = arr[5].ValueKind != JsonValueKind.Null ? arr[5].GetDouble() : null,

                    // BUG (Reasonable #4): Altitude uses geometric altitude (arr[13]) instead of barometric (arr[7])
                    // arr[7] = baro_altitude, arr[13] = geo_altitude. Geo can be null more often and is less standard for ATC
                    // use barometric altitude (index 7) because it's more commonly used by ATC systems
                    Altitude = arr[7].ValueKind != JsonValueKind.Null ? arr[7].GetDouble() : null,

                    Velocity = arr[9].ValueKind != JsonValueKind.Null ? arr[9].GetDouble() : null,
                    OnGround = arr[8].ValueKind != JsonValueKind.Null && arr[8].GetBoolean(),
                };

                flight.Status = DetermineStatus(flight);
                flights.Add(flight);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse flight data");
        }

        // sort most recent contact first
        return flights.OrderByDescending(f => f.LastContact);
    }

    private string DetermineStatus(Flight flight)
    {
        if (flight.OnGround) return "On Ground";

        // treat 100 knots as threshold, converting to metres per second
        const double highSpeedMetersPerSec = 100 * 0.514444; // ~51.44 m/s
        if (flight.Velocity > highSpeedMetersPerSec) return "High Speed";

        if (flight.Altitude == null) return "Unknown";

        // OpenSky altitude in metres; 10000 feet ~= 3048 metres
        const double lowAltitudeThreshold = 10000 * 0.3048;
        if (flight.Altitude < lowAltitudeThreshold) return "Low Altitude";

        return "Cruising";
    }
}
