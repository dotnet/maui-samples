using SwipeViewDemos.Controls;

namespace SwipeViewDemos
{
    public partial class SwipeViewModeBehaviorPage : ContentPage
    {
        public SwipeViewModeBehaviorPage()
        {
            InitializeComponent();
        }

        void OnSwipeViewModeChanged(object sender, EventArgs e)
        {
            swipeView1.LeftItems.Mode = (SwipeMode)(sender as EnumPicker).SelectedItem;
            swipeView2.LeftItems.Mode = (SwipeMode)(sender as EnumPicker).SelectedItem;
        }

        void OnSwipeViewBehaviorChanged(object sender, EventArgs e)
        {
            swipeView1.LeftItems.SwipeBehaviorOnInvoked = (SwipeBehaviorOnInvoked)(sender as EnumPicker).SelectedItem;
            swipeView2.LeftItems.SwipeBehaviorOnInvoked = (SwipeBehaviorOnInvoked)(sender as EnumPicker).SelectedItem;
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
