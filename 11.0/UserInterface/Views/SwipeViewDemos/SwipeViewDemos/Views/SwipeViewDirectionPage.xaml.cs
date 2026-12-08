using System.Windows.Input;

namespace SwipeViewDemos
{
    public partial class SwipeViewDirectionPage : ContentPage
    {
        public ICommand FavoriteCommand { get; }
        public ICommand ShareCommand { get; }
        public ICommand DeleteCommand { get; }

        public SwipeViewDirectionPage()
        {
            InitializeComponent();

            FavoriteCommand = new Command(() => OnFavoriteSwipeItemInvoked(this, EventArgs.Empty));
            ShareCommand = new Command(async () => await DisplayAlertAsync("SwipeView", "Share invoked.", "OK"));
            DeleteCommand = new Command(() => OnDeleteSwipeItemInvoked(this, EventArgs.Empty));
            BindingContext = this;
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
