namespace SwipeViewDemos
{
    public partial class SwipeViewResourcePage : ContentPage
    {
        public SwipeViewResourcePage()
        {
            InitializeComponent();
        }

        // The two SwipeView objects share the same SwipeItem objects, which can only be shown
        // in one SwipeView at a time. So close the other SwipeView when a swipe starts.
        void OnSwipeStarted(object sender, SwipeStartedEventArgs e)
        {
            SwipeView otherSwipeView = sender == swipeView1 ? swipeView2 : swipeView1;
            otherSwipeView.Close(false);
        }

        async void OnDeleteSwipeItemInvoked(object sender, EventArgs e)
        {
            await DisplayAlertAsync("SwipeView", "Delete invoked.", "OK");
        }

        async void OnFavoriteSwipeItemInvoked(object sender, EventArgs e)
        {
            await DisplayAlertAsync("SwipeView", "Favorite invoked.", "OK");
        }
    }
}

