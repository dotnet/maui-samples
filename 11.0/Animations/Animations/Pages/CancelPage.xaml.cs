namespace Animations;

public partial class CancelPage : ContentPage
{
    CancellationTokenSource _cts;

    public CancelPage()
    {
        InitializeComponent();
    }

    // <docregion_fade_with_token>
    async void OnFadeClicked(object sender, EventArgs e)
    {
        // Store the new source before canceling the old one. Cancel() can resume the
        // previous fade inline, and that fade must already see that it was replaced.
        var previous = _cts;
        var cts = _cts = new CancellationTokenSource();
        previous?.Cancel();

        // Start each fade from fully visible, even after a fade completed or was canceled.
        GhostImg.Opacity = 1;
        FadeButton.IsEnabled = false;
        CancelButton.IsEnabled = true;
        StatusLabel.Text = "Fading...";

        // FadeToAsync returns true when the animation was canceled, and false when
        // it ran to completion. It doesn't throw when the token is canceled.
        bool canceled = await GhostImg.FadeToAsync(0, 5000, Easing.SinIn, cts.Token);

        // Reset, or a newer fade, has taken over.
        if (cts != _cts)
            return;

        StatusLabel.Text = canceled
            ? $"Canceled at opacity {GhostImg.Opacity:F2}"
            : "Completed: the ghost is gone";

        FadeButton.IsEnabled = true;
        CancelButton.IsEnabled = false;
    }

    void OnCancelClicked(object sender, EventArgs e)
    {
        _cts?.Cancel();
    }
    // </docregion_fade_with_token>

    void OnResetClicked(object sender, EventArgs e)
    {
        var previous = _cts;
        _cts = null;
        previous?.Cancel();

        GhostImg.Opacity = 1;
        StatusLabel.Text = "Ready";
        FadeButton.IsEnabled = true;
        CancelButton.IsEnabled = false;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _cts?.Cancel();
    }
}
