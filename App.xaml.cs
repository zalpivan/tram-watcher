using System.Drawing;
using System.Windows;
using System.Windows.Threading;
using H.NotifyIcon;
using H.NotifyIcon.Core;
using TramWatcher.Models;
using TramWatcher.Services;
using TramWatcher.Views;

namespace TramWatcher;

public partial class App : Application
{
    private TaskbarIcon _trayIcon = null!;
    private TrayPopup _popup = null!;
    private DispatcherTimer _timer = null!;
    private TransportService _transport = null!;
    private AppSettings _settings = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += (_, args) =>
        {
            MessageBox.Show(args.Exception.ToString(), "Tram Watcher Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };

        try
        {
            _transport = new TransportService();
            _settings = SettingsService.Load();

            _popup = new TrayPopup();
            _trayIcon = new TaskbarIcon();

            // Load icon from embedded resource
            var iconUri = new Uri("pack://application:,,,/Resources/tram.ico");
            var streamInfo = GetResourceStream(iconUri);
            if (streamInfo != null)
            {
                _trayIcon.Icon = new Icon(streamInfo.Stream);
            }
            else
            {
                // Fallback: generate a simple colored icon
                _trayIcon.Icon = GenerateFallbackIcon();
            }

            _trayIcon.ToolTipText = "Tram Watcher";
            _trayIcon.TrayPopup = _popup;
            _trayIcon.ContextMenu = BuildContextMenu();
            _trayIcon.ForceCreate();

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(_settings.RefreshIntervalSeconds)
            };
            _timer.Tick += async (_, _) => await RefreshAsync();
            _timer.Start();

            // Initial load
            Dispatcher.InvokeAsync(async () =>
            {
                if (string.IsNullOrWhiteSpace(_settings.StationName))
                    OpenSettings();
                else
                    await RefreshAsync();
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Startup failed:\n{ex}", "Tram Watcher Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    private static Icon GenerateFallbackIcon()
    {
        var bmp = new Bitmap(32, 32);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        using var brush = new SolidBrush(Color.FromArgb(166, 227, 161));
        g.FillRectangle(brush, 4, 4, 24, 24);
        using var pen = new Pen(Color.FromArgb(30, 30, 46), 2);
        g.DrawRectangle(pen, 4, 4, 24, 24);
        return System.Drawing.Icon.FromHandle(bmp.GetHicon());
    }

    private System.Windows.Controls.ContextMenu BuildContextMenu()
    {
        var menu = new System.Windows.Controls.ContextMenu();

        var settingsItem = new System.Windows.Controls.MenuItem { Header = "Settings" };
        settingsItem.Click += (_, _) => OpenSettings();
        menu.Items.Add(settingsItem);

        var refreshItem = new System.Windows.Controls.MenuItem { Header = "Refresh Now" };
        refreshItem.Click += async (_, _) => await RefreshAsync();
        menu.Items.Add(refreshItem);

        menu.Items.Add(new System.Windows.Controls.Separator());

        var exitItem = new System.Windows.Controls.MenuItem { Header = "Exit" };
        exitItem.Click += (_, _) =>
        {
            _trayIcon.Dispose();
            Shutdown();
        };
        menu.Items.Add(exitItem);

        return menu;
    }

    private void OpenSettings()
    {
        var window = new SettingsWindow(_settings);
        if (window.ShowDialog() == true && window.Result is not null)
        {
            _settings = window.Result;
            SettingsService.Save(_settings);
            _timer.Interval = TimeSpan.FromSeconds(_settings.RefreshIntervalSeconds);
            Dispatcher.InvokeAsync(async () => await RefreshAsync());
        }
    }

    private async Task RefreshAsync()
    {
        if (string.IsNullOrWhiteSpace(_settings.StationName))
        {
            _popup.Update([], "");
            return;
        }

        try
        {
            var departures = await _transport.GetDeparturesAsync(
                _settings.StationName, _settings.DirectionFilter, 3);
            _popup.Update(departures, _settings.StationName);

            if (departures.Count > 0)
            {
                var next = departures[0];
                _trayIcon.ToolTipText = $"{next.Line} -> {next.Destination} in {next.DisplayTime}";
            }
            else
            {
                _trayIcon.ToolTipText = "Tram Watcher - No departures";
            }
        }
        catch (Exception ex)
        {
            _popup.Update([], _settings.StationName);
            _trayIcon.ToolTipText = $"Error: {ex.Message}";
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _timer?.Stop();
        _trayIcon?.Dispose();
        base.OnExit(e);
    }
}
