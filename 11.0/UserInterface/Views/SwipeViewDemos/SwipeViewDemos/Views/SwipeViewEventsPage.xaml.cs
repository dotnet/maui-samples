namespace SwipeViewDemos
{
    public partial class SwipeViewEventsPage : ContentPage
    {
        int closeRequestedCount;

        public SwipeViewEventsPage()
        {
            InitializeComponent();
        }

        void OnSwipeStarted(object sender, SwipeStartedEventArgs e)
        {
            swipeStartedLabel.Text = $"{e.SwipeDirection}";
        }

        void OnSwipeChanging(object sender, SwipeChangingEventArgs e)
        {
            swipeChangingLabel.Text = $"{e.SwipeDirection}, offset {e.Offset:F0}";
        }

        void OnSwipeEnded(object sender, SwipeEndedEventArgs e)
        {
            swipeEndedLabel.Text = $"{e.SwipeDirection}, IsOpen {e.IsOpen}";
        }

        void OnCloseRequested(object sender, EventArgs e)
        {
            closeRequestedCount++;
            closeRequestedLabel.Text = closeRequestedCount == 1 ? "Raised once" : $"Raised {closeRequestedCount} times";
        }

        void OnCloseButtonClicked(object sender, EventArgs e)
        {
            swipeView.Close();
        }

        async void OnFavoriteSwipeItemInvoked(object sender, EventArgs e)
        {
            await DisplayAlertAsync("SwipeView", "Favorite invoked.", "OK");
        }

        async void OnDeleteSwipeItemInvoked(object sender, EventArgs e)
        {
            await DisplayAlertAsync("SwipeView", "Delete invoked.", "OK");
        }
    }
}
