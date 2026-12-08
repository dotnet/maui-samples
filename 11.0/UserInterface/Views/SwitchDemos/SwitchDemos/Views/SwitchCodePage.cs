namespace SwitchDemos
{
    public class SwitchCodePage : ContentPage
    {
        Label switchStateLabel;

        public SwitchCodePage()
        {
            Title = "Switch in code";

            switchStateLabel = new Label
            {
                Text = "The switch is OFF",
                Style = AppStyle("ResultLabel")
            };

            Switch switchControl = new Switch
            {
                IsToggled = false,
                OffColor = Colors.Red,
                OnColor = Colors.Orange,
                ThumbColor = Colors.Green,
                VerticalOptions = LayoutOptions.Center
            };
            SemanticProperties.SetDescription(switchControl, "Custom colors");

            switchControl.Toggled += SwitchControl_Toggled;

            // The header and cards use styles from Resources/Styles/Styles.xaml.
            Label title = new Label { Text = "Switch in code", Style = AppStyle("Title1") };
            SemanticProperties.SetHeadingLevel(title, SemanticHeadingLevel.Level1);

            VerticalStackLayout header = new VerticalStackLayout
            {
                Style = AppStyle("DemoHeader"),
                Children =
                {
                    new Label { Text = "Event handlers", Style = AppStyle("Eyebrow") },
                    title,
                    new Label { Text = "The same page as Switch in XAML, built in C#. A Toggled handler reports e.Value, and OffColor, OnColor, and ThumbColor color the Switch.", Style = AppStyle("Lead") }
                }
            };

            Grid switchRow = new Grid
            {
                ColumnSpacing = 16,
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto)
                }
            };
            switchRow.Add(new VerticalStackLayout
            {
                Spacing = 2,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    new Label { Text = "Custom colors", Style = AppStyle("Headline") },
                    new Label { Text = "Red when off, orange when on, with a green thumb", Style = AppStyle("Caption") }
                }
            }, 0, 0);
            switchRow.Add(switchControl, 1, 0);

            Border demoSurface = new Border
            {
                Style = AppStyle("DemoSurface"),
                Content = new VerticalStackLayout
                {
                    Spacing = 16,
                    Children =
                    {
                        switchRow,
                        new Border { Style = AppStyle("Result"), Content = switchStateLabel }
                    }
                }
            };

            Grid grid = new Grid
            {
                Style = AppStyle("DemoLayout"),
                RowDefinitions =
                {
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto)
                }
            };
            grid.Add(header, 0, 0);
            grid.Add(demoSurface, 0, 1);

            Content = new ScrollView { Content = grid };
        }

        void SwitchControl_Toggled(object sender, ToggledEventArgs e)
        {
            string stateName = e.Value ? "ON" : "OFF";
            switchStateLabel.Text = $"The switch is {stateName}";
        }

        static Style AppStyle(string key) => (Style)Application.Current!.Resources[key];
    }
}
