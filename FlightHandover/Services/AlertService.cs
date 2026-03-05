using FlightHandover.Models;

namespace FlightHandover.Services;

public class AlertService
{
    private readonly List<FlightAlert> _alerts = new();
    private int _nextId = 1;

    public AlertService()
    {
        // Seed some example alerts
        AddAlert("QFA001", "Velocity data unavailable for extended period", AlertSeverity.Warning);
        AddAlert("JST521", "Last contact over 5 minutes ago", AlertSeverity.Critical);
        AddAlert("VOZ858", "Altitude reporting inconsistency detected", AlertSeverity.Info);
    }

    public IEnumerable<FlightAlert> GetAlerts()
    {
        // return only active alerts; dismissed items stay in list for history but are hidden
        return _alerts.Where(a => !a.Dismissed);
    }

    public void AddAlert(string callsign, string message, AlertSeverity severity)
    {
        _alerts.Add(new FlightAlert
        {
            Id = _nextId++,
            Callsign = callsign,
            Message = message,
            Severity = severity
        });
    }

    public void DismissAlert(int id)
    {
        var alert = _alerts.FirstOrDefault(a => a.Id == id);
        if (alert != null)
            alert.Dismissed = true;
    }
}
