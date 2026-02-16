using System.Text.Json.Serialization;

namespace TramWatcher.Models;

public class StationboardResponse
{
    [JsonPropertyName("station")]
    public Location? Station { get; set; }

    [JsonPropertyName("stationboard")]
    public List<Journey> Stationboard { get; set; } = [];
}

public class Location
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}

public class Journey
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("category")]
    public string? Category { get; set; }

    [JsonPropertyName("number")]
    public string? Number { get; set; }

    [JsonPropertyName("to")]
    public string? To { get; set; }

    [JsonPropertyName("stop")]
    public Stop? Stop { get; set; }
}

public class Stop
{
    [JsonPropertyName("departure")]
    public string? Departure { get; set; }

    [JsonPropertyName("departureTimestamp")]
    public long? DepartureTimestamp { get; set; }

    [JsonPropertyName("platform")]
    public string? Platform { get; set; }

    [JsonPropertyName("prognosis")]
    public Prognosis? Prognosis { get; set; }
}

public class Prognosis
{
    [JsonPropertyName("departure")]
    public string? Departure { get; set; }

    [JsonPropertyName("platform")]
    public string? Platform { get; set; }
}

public class LocationsResponse
{
    [JsonPropertyName("stations")]
    public List<Location> Stations { get; set; } = [];
}
