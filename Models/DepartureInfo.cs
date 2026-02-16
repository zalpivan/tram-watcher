namespace TramWatcher.Models;

public class DepartureInfo
{
    public required string Line { get; init; }
    public required string Destination { get; init; }
    public required DateTime ScheduledDeparture { get; init; }
    public DateTime? ExpectedDeparture { get; init; }

    public int MinutesUntilDeparture
    {
        get
        {
            var departureTime = ExpectedDeparture ?? ScheduledDeparture;
            return Math.Max(0, (int)(departureTime - DateTime.Now).TotalMinutes);
        }
    }

    public int DelayMinutes
    {
        get
        {
            if (ExpectedDeparture is null) return 0;
            return Math.Max(0, (int)(ExpectedDeparture.Value - ScheduledDeparture).TotalMinutes);
        }
    }

    public string DisplayTime
    {
        get
        {
            var mins = MinutesUntilDeparture;
            return mins <= 0 ? "now" : $"{mins}'";
        }
    }

    public string DelayText => DelayMinutes > 0 ? $"+{DelayMinutes}" : "";
}
