namespace StackLayoutDemos.Views.Code
{
    public class VerticalStackLayoutPage : ContentPage
    {
        public VerticalStackLayoutPage()
        {
            Title = "Vertical stack";

            StackLayout stackLayout = new StackLayout { Margin = new Thickness(20) };

            stackLayout.Add(new Label { Text = "Primary colors" });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Rose"), HeightRequest = 40 });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Yellow"), HeightRequest = 40 });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Blue"), HeightRequest = 40 });
            stackLayout.Add(new Label { Text = "Secondary colors" });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Green"), HeightRequest = 40 });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Orange"), HeightRequest = 40 });
            stackLayout.Add(new BoxView { Color = AppResources.Color("Violet"), HeightRequest = 40 });

            Content = DemoChrome.Create(
                "Vertical stack",
                "A StackLayout stacks its children from top to bottom. Its default Spacing is 0, so the boxes touch.",
                stackLayout);
        }
    }
}
