namespace SwipeGesture
{
    public class SwipeContainerPageCS : ContentPage
    {
        private Label resultLabel;

        public SwipeContainerPageCS()
        {
            Title = "Swipe container";

            CreateUI();
        }

        private void CreateUI()
        {
            var boxView = new BoxView
            {
                Color = AppResources.Color("Teal"),
                CornerRadius = 18,
                WidthRequest = 300,
                HeightRequest = 300
            };

            var swipeContainer = new SwipeContainer
            {
                Content = boxView,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            swipeContainer.Swipe += OnSwipeDetected;

            // Decorative icon. InputTransparent lets swipes reach the SwipeContainer underneath.
            var swipeIcon = new Label
            {
                Text = MaterialIcons.OpenWith,
                Style = AppResources.Style("Icon"),
                FontSize = 72,
                TextColor = Colors.White,
                Opacity = 0.9,
                InputTransparent = true,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

            resultLabel = new Label
            {
                Text = "You swiped: nothing yet",
                Style = AppResources.Style("Value")
            };

            var demo = new Grid
            {
                RowSpacing = 16,
                RowDefinitions =
                {
                    new RowDefinition(GridLength.Star),
                    new RowDefinition(GridLength.Auto)
                }
            };
            demo.Add(swipeContainer, 0, 0);
            demo.Add(swipeIcon, 0, 0);
            demo.Add(resultLabel, 0, 1);

            Content = DemoChrome.Create(
                "Swipe container",
                "Swipe inside the tile with a single finger. SwipeContainer, a ContentView with four SwipeGestureRecognizers, raises its own Swipe event.",
                demo);
        }

        private void OnSwipeDetected(object sender, SwipedEventArgs e)
        {
            resultLabel.Text = $"You swiped: {e.Direction.ToString()}";
        }
    }
}
