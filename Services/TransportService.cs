using System.Net.Http;
using System.Text.Json;
using TramWatcher.Models;

namespace TramWatcher.Services;

public class TransportService
{
    private static readonly HttpClient Http = new()
    {
        BaseAddress = new Uri("https://transport.opendata.ch/v1/"),
        Timeout = TimeSpan.FromSeconds(10)
    };

    public async Task<List<Location>> SearchStationsAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            return [];

        var url = $"locations?query={Uri.EscapeDataString(query)}&type=station";
        var response = await Http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<LocationsResponse>(json);
        return result?.Stations
            .Where(s => !string.IsNullOrWhiteSpace(s.Name))
            .ToList() ?? [];
    }

    public async Task<List<string>> GetDestinationsAsync(string station)
    {
        var url = $"stationboard?station={Uri.EscapeDataString(station)}&limit=40";
        var response = await Http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<StationboardResponse>(json);

        return result?.Stationboard
            .Select(j => j.To!)
            .Where(to => !string.IsNullOrWhiteSpace(to))
            .Distinct()
            .Order()
            .ToList() ?? [];
    }

    public async Task<List<DepartureInfo>> GetDeparturesAsync(
        string station, string? directionFilter = null, int count = 3)
    {
        var url = $"stationboard?station={Uri.EscapeDataString(station)}&limit=15";
        var response = await Http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<StationboardResponse>(json);

        if (result?.Stationboard is null)
            return [];

        var departures = result.Stationboard
            .Where(j => j.Stop?.DepartureTimestamp is not null)
            .Where(j => string.IsNullOrWhiteSpace(directionFilter)
                || (j.To?.Contains(directionFilter, StringComparison.OrdinalIgnoreCase) ?? false))
            .Select(j =>
            {
                var scheduled = DateTimeOffset.FromUnixTimeSeconds(j.Stop!.DepartureTimestamp!.Value).LocalDateTime;
                DateTime? expected = null;
                if (j.Stop.Prognosis?.Departure is string prog
                    && DateTimeOffset.TryParse(prog, out var progDto))
                {
                    expected = progDto.LocalDateTime;
                }

                return new DepartureInfo
                {
                    Line = (j.Category?.Trim() + " " + j.Number?.Trim()).Trim(),
                    Destination = j.To ?? "?",
                    ScheduledDeparture = scheduled,
                    ExpectedDeparture = expected
                };
            })
            .Where(d => d.MinutesUntilDeparture >= 0)
            .OrderBy(d => d.ExpectedDeparture ?? d.ScheduledDeparture)
            .Take(count)
            .ToList();

        return departures;
    }
}
