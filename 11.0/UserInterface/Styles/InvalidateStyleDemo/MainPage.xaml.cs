namespace InvalidateStyleDemo;

public partial class MainPage : ContentPage
{
    private bool _styleToggled;
    private bool _visualStateToggled;

    public MainPage()
    {
        InitializeComponent();
    }

    // <docregion:invalidate-style>
    private void OnChangeStyleClicked(object? sender, EventArgs e)
    {
        var style = (Style)Resources["StyledButtonStyle"];

        if (!_styleToggled)
        {
            // Mutate existing setter values
            style.Setters[0].Value = Color.FromArgb("#EA580C");   // BackgroundColor
            style.Setters[2].Value = 24d;                         // FontSize
        }
        else
        {
            // Revert to original values
            style.Setters[0].Value = Color.FromArgb("#1D4ED8");
            style.Setters[2].Value = 18d;
        }

        // Reapply the mutated style
        StyledButton.InvalidateStyle();

        _styleToggled = !_styleToggled;
        StyleStatusLabel.Text = _styleToggled
            ? "Current: orange background, FontSize 24"
            : "Current: blue background, FontSize 18";
    }
    // </docregion:invalidate-style>

    // <docregion:invalidate-visual-states>
    private void OnChangeVisualStateClicked(object? sender, EventArgs e)
    {
        var style = (Style)Resources["StatefulLabelStyle"];

        // The VisualStateGroups are in the last setter of the style
        var vsgSetter = style.Setters[^1];
        var groups = (VisualStateGroupList)vsgSetter.Value!;
        var commonStates = groups[0];
        var normalState = commonStates.States[0];
        var pointerOverState = commonStates.States[1];

        if (!_visualStateToggled)
        {
            // Mutate the Normal state background
            normalState.Setters[0].Value = Color.FromArgb("#F59E0B");
            normalState.Setters[1].Value = Color.FromArgb("#17151F");

            // Mutate the PointerOver state background
            pointerOverState.Setters[0].Value = Color.FromArgb("#16A34A");
            pointerOverState.Setters[1].Value = Color.FromArgb("#17151F");
        }
        else
        {
            // Revert to original values
            normalState.Setters[0].Value = Color.FromArgb("#5B21B6");
            normalState.Setters[1].Value = Colors.White;

            pointerOverState.Setters[0].Value = Color.FromArgb("#1D4ED8");
            pointerOverState.Setters[1].Value = Colors.White;
        }

        // Reapply the mutated visual states
        VisualStateManager.InvalidateVisualStates(StatefulLabel);

        _visualStateToggled = !_visualStateToggled;
        VisualStateStatusLabel.Text = _visualStateToggled
            ? "Normal: amber bg / PointerOver: green bg"
            : "Normal: violet bg / PointerOver: blue bg";
    }
    // </docregion:invalidate-visual-states>
}
