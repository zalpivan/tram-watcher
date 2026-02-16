using System.Windows;
using System.Windows.Controls;
using TramWatcher.Models;

namespace TramWatcher.Views;

public partial class TrayPopup : UserControl
{
    public TrayPopup()
    {
        InitializeComponent();
    }

    public void Update(List<DepartureInfo> departures, string stationName)
    {
        HeaderText.Text = string.IsNullOrWhiteSpace(stationName) ? "Departures" : stationName;

        if (departures.Count == 0)
        {
            StatusText.Text = string.IsNullOrWhiteSpace(stationName)
                ? "Configure station in settings"
                : "No departures found";
            StatusText.Visibility = Visibility.Visible;
        }
        else
        {
            StatusText.Visibility = Visibility.Collapsed;
        }

        DeparturesList.ItemsSource = departures;
        UpdatedText.Text = $"Updated {DateTime.Now:HH:mm:ss}";
    }
}
