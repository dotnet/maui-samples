namespace NavigationPageTitleView
{
    public partial class TitleViewPage : ContentPage
    {
        List<View> _views;
        int _index = 0;

        public TitleViewPage()
        {
            InitializeComponent();

            _views = new List<View>
            {
                new SearchBar { HeightRequest = 44, WidthRequest = 300 },
                new ActivityIndicator { IsRunning = true },
                new BoxView { Color = AppResources.Color("Rose"), CornerRadius = 8, WidthRequest = 120, HeightRequest = 28 },
                new Button { Text = "Save", HeightRequest = 36, MinimumHeightRequest = 36, Padding = new Thickness(16, 0) },
                new DatePicker { },
                new Editor { Placeholder = "Enter text in Editor", WidthRequest = 300, HeightRequest = 40 },
                new Entry { Placeholder = "Enter text in Entry", WidthRequest = 300 },
                new Image { Source = "coffee.png", HeightRequest = 44 },
                new Label { Text = "Label text" },
                new Picker { ItemsSource = Enumerable.Range(0,10).Select(i => $"Item {i}").ToList(), Title = "Picker", WidthRequest = 300 },
                new ProgressBar { Progress = .5, WidthRequest = 300  },
                new Slider { HeightRequest = 44, WidthRequest = 300 },
                new Stepper { },
                new Switch {},
                new TimePicker {}
            };
        }

        void OnButtonClicked(object? sender, EventArgs e)
        {
            View view = _views[_index++];
            NavigationPage.SetTitleView(this, CreateTitleView(view));
            currentViewLabel.Text = view.GetType().Name;
            positionLabel.Text = $"View {_index} of {_views.Count}";
            if (_index >= _views.Count)
                _index = 0;
        }

        View CreateTitleView(View view)
        {
            view.HorizontalOptions = LayoutOptions.Fill;
            view.VerticalOptions = LayoutOptions.Center;

            var titleView = new StackLayout
            {
                Children = { view },
                Margin = new Thickness(15,0)
            };
            return titleView;
        }
    }
}
