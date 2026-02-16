# Tram Watcher

A Windows system tray application that shows real-time public transport departures from Swiss stations, powered by the [transport.opendata.ch](https://transport.opendata.ch) API.

![Settings](.github/settings.png)

## Features

- **System tray integration** — runs in the background, click the icon to see upcoming departures
- **Station search** with autocomplete for all Swiss public transport stations
- **Direction filtering** — optionally show only departures heading a specific way
- **Live departure countdown** — displays minutes until departure (e.g. "5'", "now")
- **Delay indicators** — shows real-time delay information when available
- **Configurable refresh interval** (default: 30 seconds, minimum: 10 seconds)
- **Dark themed UI** with Catppuccin-inspired colors

## Getting Started

### Requirements

- Windows 10/11 (x64)
- No other dependencies — the published executable is self-contained

### Download

Grab `TramWatcher.exe` from the [latest release](../../releases/latest) and run it. The app starts in the system tray. On first launch, the settings window opens automatically so you can pick your station.

### Build from source

Requires [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
# Run in development
dotnet run --project TramWatcher.csproj

# Publish a self-contained single-file executable
dotnet publish TramWatcher.csproj -c Release -o publish
```

The output is a single `publish/TramWatcher.exe` (~134 MB, includes the .NET runtime).

## Usage

| Action | Result |
|---|---|
| **Left-click** tray icon | Show departure popup |
| **Right-click** tray icon | Context menu (Settings, Refresh, Exit) |

### Settings

- **Station** — type to search, then select from the dropdown
- **Direction** — optionally filter departures by destination
- **Refresh interval** — how often to poll for new data (in seconds)

Settings are stored at `%AppData%\TramWatcher\settings.json`.

## Project Structure

```
tram-watcher/
├── App.xaml(.cs)              # Application entry, tray icon, refresh loop
├── Views/
│   ├── TrayPopup.xaml(.cs)    # Departure list popup
│   └── SettingsWindow.xaml(.cs) # Configuration dialog
├── Services/
│   ├── TransportService.cs    # transport.opendata.ch API client
│   └── SettingsService.cs     # JSON settings persistence
├── Models/
│   ├── AppSettings.cs         # Configuration model
│   ├── DepartureInfo.cs       # Departure display model
│   └── TransportApi.cs        # API response models
└── Resources/
    └── tram.ico               # Tray icon
```

## API

Uses the free [Swiss public transport API](https://transport.opendata.ch) (v1):

- `GET /v1/locations?query=…&type=station` — station search
- `GET /v1/stationboard?station=…&limit=…` — departure board

No API key required.

## License

MIT
