namespace GridDemos.Views.Code
{
    public class BasicGridPage : ContentPage
    {
        public BasicGridPage()
        {
            Grid grid = new Grid
            {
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
            // The BoxView and Label are in row 0 and column 0, and so only need to be added to the
            // Grid to obtain the default row and column settings.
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

            // This BoxView and Label are in row 0 and column 1, which are specified as arguments
            // to the Add method. 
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
            // This BoxView and Label are in row 1 and column 0, which are specified as arguments
            // to the Add method overload.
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

            // This BoxView and Label are in row 1 and column 1, which are specified as arguments
            // to the Add method overload.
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
            // Alternatively, the BoxView and Label can be positioned in cells with the Grid.SetRow
            // and Grid.SetColumn methods.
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

            Title = "Rows and columns";
            Content = DemoChrome.Create(
                "Rows and columns",
                "new GridLength(2, GridUnitType.Star) makes the first row twice as tall as the second, the last row is 100 tall, and Grid.SetColumnSpan spans both columns.",
                grid);
        }
    }
}
