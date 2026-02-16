namespace TramWatcher.Models;

public class AppSettings
{
    public string StationName { get; set; } = "";
    public string? DirectionFilter { get; set; }
    public int RefreshIntervalSeconds { get; set; } = 30;
}
