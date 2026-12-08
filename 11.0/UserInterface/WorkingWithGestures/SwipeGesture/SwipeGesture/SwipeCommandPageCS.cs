namespace SwipeGesture
{
    public class SwipeCommandPageCS : ContentPage
    {
        private Label resultLabel;
        private BoxView swipeBox;

        public SwipeCommandPageCS()
        {
            Title = "Swipe commands";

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

            // Add command-based gesture recognizers
            AddCommandGestureRecognizers();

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

            // Result label with binding
            resultLabel = new Label
            {
                Style = AppResources.Style("Value")
            };

            resultLabel.SetBinding(Label.TextProperty, "SwipeDirection");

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
                "Swipe commands",
                "Swipe inside the tile with a single finger. Each SwipeGestureRecognizer runs the view model's SwipeCommand, passing its direction as the CommandParameter.",
                demo);

            // Set the ViewModel
            BindingContext = new SwipeCommandPageViewModel();
        }

        private void AddCommandGestureRecognizers()
        {
            var leftSwipeGesture = new SwipeGestureRecognizer 
            { 
                Direction = SwipeDirection.Left, 
                CommandParameter = "Left" 
            };
            leftSwipeGesture.SetBinding(SwipeGestureRecognizer.CommandProperty, "SwipeCommand");

            var rightSwipeGesture = new SwipeGestureRecognizer 
            { 
                Direction = SwipeDirection.Right, 
                CommandParameter = "Right" 
            };
            rightSwipeGesture.SetBinding(SwipeGestureRecognizer.CommandProperty, "SwipeCommand");

            var upSwipeGesture = new SwipeGestureRecognizer 
            { 
                Direction = SwipeDirection.Up, 
                CommandParameter = "Up" 
            };
            upSwipeGesture.SetBinding(SwipeGestureRecognizer.CommandProperty, "SwipeCommand");

            var downSwipeGesture = new SwipeGestureRecognizer 
            { 
                Direction = SwipeDirection.Down, 
                CommandParameter = "Down" 
            };
            downSwipeGesture.SetBinding(SwipeGestureRecognizer.CommandProperty, "SwipeCommand");

            swipeBox.GestureRecognizers.Add(leftSwipeGesture);
            swipeBox.GestureRecognizers.Add(rightSwipeGesture);
            swipeBox.GestureRecognizers.Add(upSwipeGesture);
            swipeBox.GestureRecognizers.Add(downSwipeGesture);
        }
    }
}
