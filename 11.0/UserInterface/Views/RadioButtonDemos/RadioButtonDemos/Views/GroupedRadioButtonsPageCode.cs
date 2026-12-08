namespace RadioButtonDemos
{
    public class GroupedRadioButtonsPageCode : ContentPage
    {
        Label colorLabel;
        Label fruitLabel;

        public GroupedRadioButtonsPageCode()
        {
            colorLabel = new Label { Text = "You have chosen:", Style = AppStyle("ResultLabel") };
            fruitLabel = new Label { Text = "You have chosen:", Style = AppStyle("ResultLabel") };

            RadioButton redRadioButton = new RadioButton { Content = "Red", GroupName = "colors" };
            redRadioButton.CheckedChanged += OnColorsRadioButtonCheckedChanged;
            RadioButton greenRadioButton = new RadioButton { Content = "Green", GroupName = "colors" };
            greenRadioButton.CheckedChanged += OnColorsRadioButtonCheckedChanged;
            RadioButton blueRadioButton = new RadioButton { Content = "Blue", GroupName = "colors" };
            blueRadioButton.CheckedChanged += OnColorsRadioButtonCheckedChanged;
            RadioButton otherColorRadioButton = new RadioButton { Content = "Other", GroupName = "colors" };
            otherColorRadioButton.CheckedChanged += OnColorsRadioButtonCheckedChanged;

            RadioButton appleRadioButton = new RadioButton { Content = "Apple" };
            appleRadioButton.CheckedChanged += OnFruitsRadioButtonCheckedChanged;
            RadioButton bananaRadioButton = new RadioButton { Content = "Banana" };
            bananaRadioButton.CheckedChanged += OnFruitsRadioButtonCheckedChanged;
            RadioButton pineappleRadioButton = new RadioButton { Content = "Pineapple" };
            pineappleRadioButton.CheckedChanged += OnFruitsRadioButtonCheckedChanged;
            RadioButton otherFruitRadioButton = new RadioButton { Content = "Other" };
            otherFruitRadioButton.CheckedChanged += OnFruitsRadioButtonCheckedChanged;

            VerticalStackLayout colorStackLayout = new VerticalStackLayout
            {
                Children =
                {
                    new Label { Text = "What's your favorite color?", Style = AppStyle("Headline") },
                    redRadioButton,
                    greenRadioButton,
                    blueRadioButton,
                    otherColorRadioButton
                }
            };

            VerticalStackLayout fruitStackLayout = new VerticalStackLayout
            {
                Children =
                {
                    new Label { Text = "What's your favorite fruit?", Style = AppStyle("Headline") },
                    appleRadioButton,
                    bananaRadioButton,
                    pineappleRadioButton,
                    otherFruitRadioButton
                }
            };

            // All of the RadioButtons in this layout will automatically be given the GroupName 'fruits'.
            RadioButtonGroup.SetGroupName(fruitStackLayout, "fruits");

            // The header and cards use styles from Resources/Styles/Styles.xaml.
            Label title = new Label { Text = "Groups in code", Style = AppStyle("Title1") };
            SemanticProperties.SetHeadingLevel(title, SemanticHeadingLevel.Level1);

            VerticalStackLayout header = new VerticalStackLayout
            {
                Style = AppStyle("DemoHeader"),
                Children =
                {
                    new Label { Text = "Grouping", Style = AppStyle("Eyebrow") },
                    title,
                    new Label { Text = "The same groups as Groups in XAML, built in C#. The color RadioButtons set GroupName, and RadioButtonGroup.SetGroupName groups the fruit layout.", Style = AppStyle("Lead") }
                }
            };

            Grid grid = new Grid
            {
                Style = AppStyle("DemoLayout"),
                RowDefinitions =
                {
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto)
                }
            };
            grid.Add(header, 0, 0);
            grid.Add(CreateDemoSurface("GroupName property", colorStackLayout, colorLabel), 0, 1);
            grid.Add(CreateDemoSurface("RadioButtonGroup.GroupName", fruitStackLayout, fruitLabel), 0, 2);

            Title = "Groups in code";
            Content = new ScrollView { Content = grid };
        }

        void OnColorsRadioButtonCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            // CheckedChanged also fires for the RadioButton that's unchecked.
            if (!e.Value)
                return;

            RadioButton button = sender as RadioButton;
            colorLabel.Text = $"You have chosen: {button.Content}";
        }

        void OnFruitsRadioButtonCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (!e.Value)
                return;

            RadioButton button = sender as RadioButton;
            fruitLabel.Text = $"You have chosen: {button.Content}";
        }

        static Border CreateDemoSurface(string heading, View radioButtons, Label resultLabel)
        {
            return new Border
            {
                Style = AppStyle("DemoSurface"),
                Content = new VerticalStackLayout
                {
                    Spacing = 12,
                    Children =
                    {
                        new Label { Text = heading, Style = AppStyle("SectionHeader") },
                        radioButtons,
                        new Border { Style = AppStyle("Result"), Content = resultLabel }
                    }
                }
            };
        }

        static Style AppStyle(string key) => (Style)Application.Current!.Resources[key];
    }
}
