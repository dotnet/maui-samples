namespace GridDemos.Views.Code
{
    public class GridSpacingPage : ContentPage
    {
        public GridSpacingPage()
        {
            Grid grid = new Grid
            {
                RowSpacing = 6,
                ColumnSpacing = 6,
                RowDefinitions =
                {
                    new RowDefinition { Height = new GridLength(2, GridUnitType.Star) },
                    new RowDefinition(),
                    new RowDefinition { Height = new GridLength(100) }
                },
                ColumnDefinitions =
                {
                    new ColumnDefinition(),
                    new ColumnDefinition()
                }
            };

            // Row 0
            grid.Add(new BoxView
            {
                Color = AppResources.Color("DeepGreen")
            });
            grid.Add(new Label
            {
                Style = AppResources.Style("CellLabel"),
                Text = "Row 0, Column 0",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            });

            grid.Add(new BoxView
            {
                Color = AppResources.Color("DeepBlue")
            }, 1, 0);
            grid.Add(new Label
            {
                Style = AppResources.Style("CellLabel"),
                Text = "Row 0, Column 1",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            }, 1, 0);

            // Row 1
            grid.Add(new BoxView
            {
                Color = AppResources.Color("DeepTeal")
            }, 0, 1);
            grid.Add(new Label
            {
                Style = AppResources.Style("CellLabel"),
                Text = "Row 1, Column 0",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            }, 0, 1);

            grid.Add(new BoxView
            {
                Color = AppResources.Color("DeepViolet")
            }, 1, 1);
            grid.Add(new Label
            {
                Style = AppResources.Style("CellLabel"),
                Text = "Row 1, Column 1",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            }, 1, 1);

            // Row 2
            BoxView boxView = new BoxView { Color = AppResources.Color("DeepRose") };
            Grid.SetRow(boxView, 2);
            Grid.SetColumnSpan(boxView, 2);
            Label label = new Label
            {
                Style = AppResources.Style("CellLabel"),
                Text = "Row 2, Columns 0 and 1",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            Grid.SetRow(label, 2);
            Grid.SetColumnSpan(label, 2);

            grid.Add(boxView);
            grid.Add(label);

            Title = "Grid spacing";
            Content = DemoChrome.Create(
                "Grid spacing",
                "RowSpacing = 6 and ColumnSpacing = 6 add a gap between the rows and between the columns.",
                grid);
        }
    }
}
