using Microsoft.Maui.Layouts;

namespace AbsoluteLayoutDemos.Views.Code
{
    public class ProportionalDemoPage : ContentPage
    {
        public ProportionalDemoPage()
        {
            BoxView blue = new BoxView { Color = AppResources.Color("Blue") };
            AbsoluteLayout.SetLayoutBounds(blue, new Rect(0.5, 0, 100, 25));
            AbsoluteLayout.SetLayoutFlags(blue, AbsoluteLayoutFlags.PositionProportional);

            BoxView green = new BoxView { Color = AppResources.Color("Green") };
            AbsoluteLayout.SetLayoutBounds(green, new Rect(0, 0.5, 25, 100));
            AbsoluteLayout.SetLayoutFlags(green, AbsoluteLayoutFlags.PositionProportional);

            BoxView red = new BoxView { Color = AppResources.Color("Rose") };
            AbsoluteLayout.SetLayoutBounds(red, new Rect(1, 0.5, 25, 100));
            AbsoluteLayout.SetLayoutFlags(red, AbsoluteLayoutFlags.PositionProportional);

            BoxView neutral = new BoxView();
            neutral.SetAppThemeColor(BoxView.ColorProperty, AppResources.Color("TextPrimaryLight"), AppResources.Color("TextPrimaryDark"));
            AbsoluteLayout.SetLayoutBounds(neutral, new Rect(0.5, 1, 100, 25));
            AbsoluteLayout.SetLayoutFlags(neutral, AbsoluteLayoutFlags.PositionProportional);

            Label label = new Label { Text = "Centered text" };
            AbsoluteLayout.SetLayoutBounds(label, new Rect(0.5, 0.5, 110, 25));
            AbsoluteLayout.SetLayoutFlags(label, AbsoluteLayoutFlags.PositionProportional);

            Title = "Proportional position";
            AbsoluteLayout absoluteLayout = new AbsoluteLayout
            {
                Children =
                {
                    blue,
                    green,
                    red,
                    neutral,
                    label
                }
            };
            Content = DemoChrome.Create(
                "Proportional position",
                "AbsoluteLayoutFlags.PositionProportional makes X and Y proportional (0 to 1) while width and height stay absolute, so the children sit at the edges and the center.",
                absoluteLayout);
        }
    }
}

