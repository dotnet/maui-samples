namespace PhotoPuzzle.Controls;

public partial class StepBar : ContentView
{
    public static readonly BindableProperty StepProperty =
        BindableProperty.Create(nameof(Step), typeof(int), typeof(StepBar), 1,
                                propertyChanged: (bindable, _, _) => ((StepBar)bindable).UpdateSteps());

    // The current step, from 1 (Pick) to 4 (Play)
    public int Step
    {
        get => (int)GetValue(StepProperty);
        set => SetValue(StepProperty, value);
    }

    public StepBar()
    {
        InitializeComponent();
        UpdateSteps();
    }

    void UpdateSteps()
    {
        for (int i = 0; i < steps.Count; i++)
        {
            var chip = (Border)steps[i];
            var label = (Label)chip.Content!;
            bool isCurrent = i + 1 == Step;

            if (isCurrent)
            {
                chip.Background = (Color)Application.Current!.Resources["Orange"];
                label.TextColor = (Color)Application.Current.Resources["OnOrange"];
            }
            else
            {
                chip.ClearValue(Border.BackgroundProperty);
                label.ClearValue(Label.TextColorProperty);
            }

            SemanticProperties.SetDescription(chip, isCurrent ? $"{label.Text}, current step" : label.Text);
        }
    }
}
