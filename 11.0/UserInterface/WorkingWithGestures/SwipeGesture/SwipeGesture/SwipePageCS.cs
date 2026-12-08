namespace SwipeGesture
{
    public class SwipePageCS : ContentPage
    {
        private Label resultLabel;
        private BoxView swipeBox;

        public SwipePageCS()
        {
            Title = "Swipe events";

            CreateUI();
        }

        private void CreateUI()
        {
            swipeBox = new BoxView
            {
                Color = AppResources.Color("Teal"),
                CornerRadius = 24,
                WidthRequest = 300,
                HeightRequest = 300,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

            // Add gesture recognizers
            AddGestureRecognizers();

            // Decorative icon. InputTransparent lets swipes reach the BoxView underneath.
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
            demo.Add(swipeBox, 0, 0);
            demo.Add(swipeIcon, 0, 0);
            demo.Add(resultLabel, 0, 1);

            Content = DemoChrome.Create(
                "Swipe events",
                "Swipe inside the tile with a single finger. A SwipeGestureRecognizer for each direction raises the Swiped event.",
                demo);
        }

        private void AddGestureRecognizers()
        {
            var leftSwipeGesture = new SwipeGestureRecognizer { Direction = SwipeDirection.Left };
            leftSwipeGesture.Swiped += OnSwipeDetected;

            var rightSwipeGesture = new SwipeGestureRecognizer { Direction = SwipeDirection.Right };
            rightSwipeGesture.Swiped += OnSwipeDetected;

            var upSwipeGesture = new SwipeGestureRecognizer { Direction = SwipeDirection.Up };
            upSwipeGesture.Swiped += OnSwipeDetected;

            var downSwipeGesture = new SwipeGestureRecognizer { Direction = SwipeDirection.Down };
            downSwipeGesture.Swiped += OnSwipeDetected;

            swipeBox.GestureRecognizers.Add(leftSwipeGesture);
            swipeBox.GestureRecognizers.Add(rightSwipeGesture);
            swipeBox.GestureRecognizers.Add(upSwipeGesture);
            swipeBox.GestureRecognizers.Add(downSwipeGesture);
        }

        private void OnSwipeDetected(object sender, SwipedEventArgs e)
        {
            resultLabel.Text = $"You swiped: {e.Direction.ToString()}";
        }
    }
}
