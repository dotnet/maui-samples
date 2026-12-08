using System.Collections.ObjectModel;
using LongPressGesture.Models;

namespace LongPressGesture.Views;

public partial class GestureStatePage : ContentPage
{
    readonly ObservableCollection<StateEvent> events = [];

    public GestureStatePage()
    {
        InitializeComponent();
        BindableLayout.SetItemsSource(eventLog, events);
    }

    void OnLongPressing(object? sender, LongPressingEventArgs e)
    {
        switch (e.Status)
        {
            case GestureStatus.Started:
                statusLabel.Text = "Long press started!";
                break;
            case GestureStatus.Running:
                statusLabel.Text = "Still pressing...";
                break;
            case GestureStatus.Completed:
                statusLabel.Text = "Long press completed!";
                break;
            case GestureStatus.Canceled:
                statusLabel.Text = "Long press cancelled.";
                break;
        }

        Log(e.Status);
        ShowLiveState();
    }

    // After the first event, show the recognizer's State instead of its default value.
    void ShowLiveState()
    {
        defaultStateLabel.IsVisible = false;
        liveStateLabel.IsVisible = true;
    }

    void Log(GestureStatus status)
    {
        var accent = status switch
        {
            GestureStatus.Started => "Blue",
            GestureStatus.Running => "Violet",
            GestureStatus.Completed => "Green",
            _ => "Rose"
        };

        events.Insert(0, new StateEvent(status.ToString(), DateTime.Now.ToString("HH:mm:ss.f"), AppResources.Color(accent)));
        if (events.Count > 8)
            events.RemoveAt(events.Count - 1);
    }
}
