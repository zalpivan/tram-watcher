using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using TramWatcher.Models;
using TramWatcher.Services;

namespace TramWatcher.Views;

public partial class SettingsWindow : Window
{
    private readonly TransportService _transport = new();
    private readonly DispatcherTimer _searchTimer;
    private bool _suppressTextChanged;
    private string _selectedStation = "";

    public AppSettings? Result { get; private set; }

    public SettingsWindow(AppSettings current)
    {
        InitializeComponent();

        _searchTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
        _searchTimer.Tick += async (_, _) =>
        {
            _searchTimer.Stop();
            await SearchStationsAsync();
        };

        IntervalBox.Text = current.RefreshIntervalSeconds.ToString();

        // If we have a saved station, show it and load its directions
        if (!string.IsNullOrWhiteSpace(current.StationName))
        {
            _suppressTextChanged = true;
            StationBox.Text = current.StationName;
            _selectedStation = current.StationName;
            _suppressTextChanged = false;
            StationHint.Text = current.StationName;

            Loaded += async (_, _) =>
            {
                await LoadDirectionsAsync(current.StationName, current.DirectionFilter);
            };
        }
    }

    private void StationBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_suppressTextChanged) return;

        _selectedStation = "";
        DirectionBox.ItemsSource = null;
        DirectionBox.Items.Clear();
        StationHint.Text = "Type to search...";

        _searchTimer.Stop();
        _searchTimer.Start();
    }

    private async Task SearchStationsAsync()
    {
        var query = StationBox.Text.Trim();
        if (query.Length < 2)
        {
            StationPopup.IsOpen = false;
            return;
        }

        try
        {
            var stations = await _transport.SearchStationsAsync(query);
            if (stations.Count > 0)
            {
                StationList.ItemsSource = stations;
                StationPopup.IsOpen = true;
            }
            else
            {
                StationPopup.IsOpen = false;
            }
        }
        catch
        {
            StationPopup.IsOpen = false;
        }
    }

    private async void StationList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (StationList.SelectedItem is not Location loc || string.IsNullOrWhiteSpace(loc.Name))
            return;

        _suppressTextChanged = true;
        StationBox.Text = loc.Name;
        StationBox.CaretIndex = loc.Name.Length;
        _selectedStation = loc.Name;
        _suppressTextChanged = false;

        StationPopup.IsOpen = false;
        StationHint.Text = loc.Name;

        await LoadDirectionsAsync(loc.Name, null);
    }

    private async Task LoadDirectionsAsync(string station, string? preselect)
    {
        DirectionBox.Items.Clear();

        try
        {
            StationHint.Text = "Loading directions...";
            var destinations = await _transport.GetDestinationsAsync(station);

            DirectionBox.Items.Add("(all directions)");
            foreach (var dest in destinations)
                DirectionBox.Items.Add(dest);

            if (preselect != null && destinations.Contains(preselect))
                DirectionBox.SelectedItem = preselect;
            else
                DirectionBox.SelectedIndex = 0;

            StationHint.Text = station;
        }
        catch
        {
            StationHint.Text = "Failed to load directions";
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_selectedStation))
        {
            MessageBox.Show("Please select a station from the search results.",
                "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(IntervalBox.Text, out var interval) || interval < 10)
        {
            MessageBox.Show("Refresh interval must be at least 10 seconds.",
                "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var direction = DirectionBox.SelectedItem as string;
        if (direction == "(all directions)") direction = null;

        Result = new AppSettings
        {
            StationName = _selectedStation,
            DirectionFilter = direction,
            RefreshIntervalSeconds = interval
        };

        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
