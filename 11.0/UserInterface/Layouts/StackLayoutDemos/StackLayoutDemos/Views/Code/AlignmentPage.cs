namespace StackLayoutDemos.Views.Code
{
    public class AlignmentPage : ContentPage
    {
        public AlignmentPage()
        {
            Title = "Alignment";

            StackLayout stackLayout = new StackLayout
            {
                Margin = new Thickness(20),
                Spacing = 6
            };

            stackLayout.Add(new Label { Text = "Start", Style = AppResources.Style("Tag"), HorizontalOptions = LayoutOptions.Start });
            stackLayout.Add(new Label { Text = "Center", Style = AppResources.Style("Tag"), HorizontalOptions = LayoutOptions.Center });
            stackLayout.Add(new Label { Text = "End", Style = AppResources.Style("Tag"), HorizontalOptions = LayoutOptions.End });
            stackLayout.Add(new Label { Text = "Fill", Style = AppResources.Style("Tag"), HorizontalOptions = LayoutOptions.Fill });

            Content = DemoChrome.Create(
                "Alignment",
                "In a vertical StackLayout, HorizontalOptions positions each child at the Start, Center, or End, or makes it Fill the width.",
                stackLayout);
        }
    }
}
