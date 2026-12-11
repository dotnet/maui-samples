using GridDemos.Converters;

namespace GridDemos.Views.Code
{
    public class ColorSlidersGridPage : ContentPage
    {
        BoxView boxView;
        Slider redSlider;
        Slider greenSlider;
        Slider blueSlider;

        public ColorSlidersGridPage()
        {
            // Root page layout
            Grid rootGrid = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition { Height = 250 },
                    new RowDefinition { Height = GridLength.Auto }
                }
            };

            boxView = new BoxView { Color = AppResources.Color("Black") };
            rootGrid.Add(boxView);

            // Child page layout
            Grid childGrid = new Grid
            {
                Margin = new Thickness(20),
                RowDefinitions =
                {
                    new RowDefinition(),
                    new RowDefinition(),
                    new RowDefinition(),
                    new RowDefinition(),
                    new RowDefinition(),
                    new RowDefinition()
                }
            };

            DoubleToIntConverter doubleToInt = new DoubleToIntConverter();

            redSlider = new Slider();
            redSlider.ValueChanged += OnSliderValueChanged;
            childGrid.Add(redSlider);

            Label redLabel = new Label { Style = AppResources.Style("Value") };
            redLabel.SetBinding(Label.TextProperty, Binding.Create(static (Slider slider) => slider.Value, converter: doubleToInt, converterParameter: "255", stringFormat: "Red = {0}", source: redSlider));
            Grid.SetRow(redLabel, 1);
            childGrid.Add(redLabel);

            greenSlider = new Slider();
            greenSlider.ValueChanged += OnSliderValueChanged;
            Grid.SetRow(greenSlider, 2);
            childGrid.Add(greenSlider);

            Label greenLabel = new Label { Style = AppResources.Style("Value") };
            greenLabel.SetBinding(Label.TextProperty, Binding.Create(static (Slider slider) => slider.Value, converter: doubleToInt, converterParameter: "255", stringFormat: "Green = {0}", source: greenSlider));
            Grid.SetRow(greenLabel, 3);
            childGrid.Add(greenLabel);

            blueSlider = new Slider();
            blueSlider.ValueChanged += OnSliderValueChanged;
            Grid.SetRow(blueSlider, 4);
            childGrid.Add(blueSlider);

            Label blueLabel = new Label { Style = AppResources.Style("Value") };
            blueLabel.SetBinding(Label.TextProperty, Binding.Create(static (Slider slider) => slider.Value, converter: doubleToInt, converterParameter: "255", stringFormat: "Blue = {0}", source: blueSlider));
            Grid.SetRow(blueLabel, 5);
            childGrid.Add(blueLabel);

            // Place the child Grid in the root Grid
            rootGrid.Add(childGrid, 0, 1);

            // Start at .NET purple (#512BD4). Set after all three sliders exist, because
            // OnSliderValueChanged reads every slider.
            redSlider.Value = 81 / 255.0;
            greenSlider.Value = 43 / 255.0;
            blueSlider.Value = 212 / 255.0;

            Title = "Nested grids";
            Content = DemoChrome.Create(
                "Nested grids",
                "A child Grid of sliders sits in the Auto row of the root Grid, below a BoxView in a row that is 250 tall.",
                rootGrid);
        }

        void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            boxView.Color = new Color((float)redSlider.Value, (float)greenSlider.Value, (float)blueSlider.Value);
        }
    }
}
