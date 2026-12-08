namespace GridDemos.Views.Code
{
    public class GridAlignmentPage : ContentPage
    {
        public GridAlignmentPage()
        {
            Grid grid = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition(),
                    new RowDefinition(),
                    new RowDefinition()
                },
                ColumnDefinitions =
                {
                    new ColumnDefinition(),
                    new ColumnDefinition(),
                    new ColumnDefinition()
                }
            };

            // Row 0
            grid.Add(new BoxView
            {
                Color = AppResources.Color("Sky")
            });
            grid.Add(new Label
            {
                Style = AppResources.Style("Tag"),
                FontSize = 14,
                Text = "Upper left",
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Start
            });

            grid.Add(new BoxView
            {
                Color = AppResources.Color("Blue")
            }, 1, 0);
            grid.Add(new Label
            {
                Style = AppResources.Style("Tag"),
                FontSize = 14,
                Text = "Upper center",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Start
            }, 1, 0);

            grid.Add(new BoxView
            {
                Color = AppResources.Color("DeepBlue")
            }, 2, 0);
            grid.Add(new Label
            {
                Style = AppResources.Style("Tag"),
                FontSize = 14,
                Text = "Upper right",
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.Start
            }, 2, 0);

            // Row 1
            grid.Add(new BoxView
            {
                Color = AppResources.Color("Blue")
            }, 0, 1);
            grid.Add(new Label
            {
                Style = AppResources.Style("Tag"),
                FontSize = 14,
                Text = "Center left",
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Center
            }, 0, 1);

            grid.Add(new BoxView
            {
                Color = AppResources.Color("DeepBlue")
            }, 1, 1);
            grid.Add(new Label
            {
                Style = AppResources.Style("Tag"),
                FontSize = 14,
                Text = "Center center",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            }, 1, 1);

            grid.Add(new BoxView
            {
                Color = AppResources.Color("Violet")
            }, 2, 1);
            grid.Add(new Label
            {
                Style = AppResources.Style("Tag"),
                FontSize = 14,
                Text = "Center right",
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.Center
            }, 2, 1);

            // Row 2
            grid.Add(new BoxView
            {
                Color = AppResources.Color("DeepBlue")
            }, 0, 2);
            grid.Add(new Label
            {
                Style = AppResources.Style("Tag"),
                FontSize = 14,
                Text = "Lower left",
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.End
            }, 0, 2);

            grid.Add(new BoxView
            {
                Color = AppResources.Color("Violet")
            }, 1, 2);
            grid.Add(new Label
            {
                Style = AppResources.Style("Tag"),
                FontSize = 14,
                Text = "Lower center",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.End
            }, 1, 2);

            grid.Add(new BoxView
            {
                Color = AppResources.Color("DeepViolet")
            }, 2, 2);
            grid.Add(new Label
            {
                Style = AppResources.Style("Tag"),
                FontSize = 14,
                Text = "Lower right",
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.End
            }, 2, 2);

            Title = "Grid alignment";
            Content = DemoChrome.Create(
                "Grid alignment",
                "HorizontalOptions and VerticalOptions set to LayoutOptions.Start, Center, or End position each label within its cell.",
                grid,
                cardPadding: 12);
        }
    }
}
