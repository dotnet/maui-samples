namespace StackLayoutDemos.Views.Code
{
    public class StackLayoutSpacingPage : ContentPage
    {
        public StackLayoutSpacingPage()
        {
            Title = "Child spacing";

            StackLayout stackLayout = new StackLayout
            {
                Margin = new Thickness(20),
                Spacing = 6
            };

            stackLayout.Add(new Label { Text = "Primary colors" });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Rose"), HeightRequest = 40 });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Yellow"), HeightRequest = 40 });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Blue"), HeightRequest = 40 });
            stackLayout.Add(new Label { Text = "Secondary colors" });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Green"), HeightRequest = 40 });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Orange"), HeightRequest = 40 });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Violet"), HeightRequest = 40 });

            Content = DemoChrome.Create(
                "Child spacing",
                "Spacing = 6 adds 6 device-independent units of space between each child.",
                stackLayout);
        }
    }
}
