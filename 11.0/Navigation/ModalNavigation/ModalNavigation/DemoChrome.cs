namespace ModalNavigation;

// Building blocks shared by the C# pages, so they look like the XAML pages.
static class DemoChrome
{
    // A header that names the API, with the page title and a short description.
    public static VerticalStackLayout Header(string eyebrow, Label titleLabel, string description)
    {
        titleLabel.Style = AppResources.Style("Title1");
        SemanticProperties.SetHeadingLevel(titleLabel, SemanticHeadingLevel.Level1);

        return new VerticalStackLayout
        {
            Style = AppResources.Style("DemoHeader"),
            Children =
            {
                new Label { Text = eyebrow, Style = AppResources.Style("Eyebrow") },
                titleLabel,
                new Label { Text = description, Style = AppResources.Style("Lead") }
            }
        };
    }

    // A round avatar that shows the initials of the Contact in the BindingContext.
    public static Border Avatar(double size, double fontSize)
    {
        var initialsLabel = new Label { Style = AppResources.Style("AvatarLabel"), FontSize = fontSize };
        initialsLabel.SetBinding(Label.TextProperty, "Initials");

        return new Border
        {
            Style = AppResources.Style("Avatar"),
            WidthRequest = size,
            HeightRequest = size,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = size / 2 },
            Content = initialsLabel
        };
    }

    public static BoxView Divider() => new() { Style = AppResources.Style("Divider") };
}
