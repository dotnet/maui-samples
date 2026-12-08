namespace StackLayoutDemos.Views.Code
{
    public class HorizontalStackLayoutPage : ContentPage
    {
        public HorizontalStackLayoutPage()
        {
            Title = "Horizontal stack";

            StackLayout stackLayout = new StackLayout
            {
                Margin = new Thickness(20),
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Center
            };

            stackLayout.Add(new BoxView { Color = AppResources.Color("Rose"), WidthRequest = 40 });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Yellow"), WidthRequest = 40 });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Blue"), WidthRequest = 40 });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Green"), WidthRequest = 40 });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Orange"), WidthRequest = 40 });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Violet"), WidthRequest = 40 });

            Content = DemoChrome.Create(
                "Horizontal stack",
                "Orientation = StackOrientation.Horizontal stacks children from left to right, and HorizontalOptions = LayoutOptions.Center centers the stack.",
                stackLayout);
        }
    }
}
