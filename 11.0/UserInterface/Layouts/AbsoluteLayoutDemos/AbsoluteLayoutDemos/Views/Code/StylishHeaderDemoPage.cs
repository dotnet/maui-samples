using Microsoft.Maui.Layouts;

namespace AbsoluteLayoutDemos.Views.Code
{
    public class StylishHeaderDemoPage : ContentPage
    {
        public StylishHeaderDemoPage()
        {
            AbsoluteLayout absoluteLayout = new AbsoluteLayout
            {
                Margin = new Thickness(20)
            };

            absoluteLayout.Add(new BoxView
            {
                Color = AppResources.Color("Violet")
            }, new Rect(0, 10, 200, 5));
            absoluteLayout.Add(new BoxView
            {
                Color = AppResources.Color("Violet")
            }, new Rect(0, 20, 200, 5));
            absoluteLayout.Add(new BoxView
            {
                Color = AppResources.Color("Violet")
            }, new Rect(10, 0, 5, 65));
            absoluteLayout.Add(new BoxView
            {
                Color = AppResources.Color("Violet")
            }, new Rect(20, 0, 5, 65));

            absoluteLayout.Add(new Label
            {
                Text = "Stylish Header",
                FontSize = 24,
                FontFamily = "InterBold"
            }, new Point(30,25));

            Label paragraph = new Label
            {
                FormattedText = new FormattedString
                {
                    Spans =
                    {
                        new Span { Text = "Although "},
                        new Span { Text = "AbsoluteLayout", FontAttributes = FontAttributes.Italic, FontFamily = "InterItalic" },
                        new Span { Text = " is usually employed for purposes other than the display of text using " },
                        new Span { Text = "Label", FontAttributes = FontAttributes.Italic, FontFamily = "InterItalic" },
                        new Span { Text = ", obviously it can be used in that way. The text continues to wrap nicely within the bounds of the container and any margin that might be applied." }
                    }
                }
            };
            absoluteLayout.Add(paragraph);
            // A width of 1 with WidthProportional makes the Label as wide as the layout, so its text wraps.
            absoluteLayout.SetLayoutBounds(paragraph, new Rect(0, 80, 1, AbsoluteLayout.AutoSize));
            absoluteLayout.SetLayoutFlags(paragraph, AbsoluteLayoutFlags.WidthProportional);

            Title = "Stylish header";
            Content = DemoChrome.Create(
                "Stylish header",
                "Each BoxView's Rect sets an absolute position and size in device-independent units. The header label gets only a Point, so it sizes itself. The paragraph also gets the full width, so its text wraps.",
                absoluteLayout);
        }
    }
}
