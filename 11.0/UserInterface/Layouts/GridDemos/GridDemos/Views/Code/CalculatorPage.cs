namespace GridDemos.Views.Code
{
    public class CalculatorPage : ContentPage
    {
        public CalculatorPage()
        {
            // Keys fill their cells, so they have square corners and no padding.
            Style digitButton = new Style(typeof(Button))
            {
                BasedOn = AppResources.Style("TonalButton"),
                Setters =
                {
                    new Setter { Property = Button.CornerRadiusProperty, Value = 0 },
                    new Setter { Property = Button.PaddingProperty, Value = new Thickness(0) },
                    new Setter { Property = Button.FontFamilyProperty, Value = "InterMedium" },
                    new Setter { Property = Button.FontSizeProperty, Value = 32 }
                }
            };

            Style functionButton = new Style(typeof(Button))
            {
                BasedOn = AppResources.Style("NeutralButton"),
                Setters =
                {
                    new Setter { Property = Button.CornerRadiusProperty, Value = 0 },
                    new Setter { Property = Button.PaddingProperty, Value = new Thickness(0) },
                    new Setter { Property = Button.FontSizeProperty, Value = 28 }
                }
            };

            Style operatorButton = new Style(typeof(Button))
            {
                BasedOn = AppResources.Style("PrimaryButton"),
                Setters =
                {
                    new Setter { Property = Button.CornerRadiusProperty, Value = 0 },
                    new Setter { Property = Button.PaddingProperty, Value = new Thickness(0) },
                    new Setter { Property = Button.FontSizeProperty, Value = 32 }
                }
            };

            Grid grid = new Grid { RowSpacing = 1, ColumnSpacing = 1 };

            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(150) });
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());

            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition());

            Label label = new Label
            {
                Text = "0",
                HorizontalTextAlignment = TextAlignment.End,
                VerticalTextAlignment = TextAlignment.End,
                TextColor = AppResources.Color("White"),
                FontSize = 60,
                FontFamily = "InterMedium",
                Padding = new Thickness(24, 0, 24, 12),
                Background = new LinearGradientBrush
                {
                    StartPoint = new Point(0, 0),
                    EndPoint = new Point(1, 1),
                    GradientStops =
                    {
                        new GradientStop(AppResources.Color("HeroStart"), 0),
                        new GradientStop(AppResources.Color("HeroEnd"), 1)
                    }
                }
            };

            grid.Add(label, 0, 0);
            Grid.SetColumnSpan(label, 4);

            grid.Add(new Button { Text = "C", Style = functionButton }, 0, 1);
            grid.Add(new Button { Text = "+/-", Style = functionButton }, 1, 1);
            grid.Add(new Button { Text = "%", Style = functionButton }, 2, 1);
            grid.Add(new Button { Text = "÷", Style = operatorButton }, 3, 1);
            grid.Add(new Button { Text = "7", Style = digitButton }, 0, 2);
            grid.Add(new Button { Text = "8", Style = digitButton }, 1, 2);
            grid.Add(new Button { Text = "9", Style = digitButton }, 2, 2);
            grid.Add(new Button { Text = "×", Style = operatorButton }, 3, 2);
            grid.Add(new Button { Text = "4", Style = digitButton }, 0, 3);
            grid.Add(new Button { Text = "5", Style = digitButton }, 1, 3);
            grid.Add(new Button { Text = "6", Style = digitButton }, 2, 3);
            grid.Add(new Button { Text = "-", Style = operatorButton }, 3, 3);
            grid.Add(new Button { Text = "1", Style = digitButton }, 0, 4);
            grid.Add(new Button { Text = "2", Style = digitButton }, 1, 4);
            grid.Add(new Button { Text = "3", Style = digitButton }, 2, 4);
            grid.Add(new Button { Text = "+", Style = operatorButton }, 3, 4);
            grid.Add(new Button { Text = ".", Style = digitButton }, 2, 5);
            grid.Add(new Button { Text = "=", Style = operatorButton }, 3, 5);

            Button zeroButton = new Button { Text = "0", Style = digitButton };
            grid.Add(zeroButton, 0, 5);
            Grid.SetColumnSpan(zeroButton, 2);

            Title = "Calculator";
            Content = DemoChrome.Create(
                "Calculator",
                "A display row that is 150 tall sits above five star rows, and Grid.SetColumnSpan widens the 0 key. The keys are layout only.",
                grid);
        }
    }
}

