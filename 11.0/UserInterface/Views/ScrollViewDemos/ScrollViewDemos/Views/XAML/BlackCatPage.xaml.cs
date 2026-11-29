namespace ScrollViewDemos.Views.XAML
{
    public partial class BlackCatPage : ContentPage
    {
        public BlackCatPage()
        {
            InitializeComponent();
        }

        async void OnButtonClicked(object sender, EventArgs e)
        {
            await scrollView.ScrollToAsync(finalLabel, ScrollToPosition.End, true);
        }

        void OnScrollViewScrolled(object sender, ScrolledEventArgs e)
        {
            Console.WriteLine($"ScrollX: {e.ScrollX}, ScrollY: {e.ScrollY}");
            scrollPositionLabel.Text = $"ScrollY: {e.ScrollY:F0}";
        }
    }
}
