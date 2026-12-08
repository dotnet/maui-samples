using Microsoft.Maui.Layouts;

namespace AbsoluteLayoutDemos.Views.Code
{
    public class ChessboardDemoPage : ContentPage
    {
        AbsoluteLayout absoluteLayout;

        public ChessboardDemoPage()
        {
            absoluteLayout = new AbsoluteLayout
            {
                Style = AppResources.Style("TintedLayout"),
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

            for (int row=0; row < 8; row++)
            {
                for (int col=0; col < 8; col++)
                {
                    // Skip every other square
                    if (((row ^ col) & 1) == 0)
                    {
                        continue;
                    }

                    BoxView boxView = new BoxView();
                    boxView.SetAppThemeColor(BoxView.ColorProperty, AppResources.Color("PrimaryLight"), AppResources.Color("PrimaryDark"));

                    // x, y, width, height
                    Rect rect = new Rect(col / 7.0, row / 7.0, 1 / 8.0, 1 / 8.0);

                    absoluteLayout.Add(boxView, rect, AbsoluteLayoutFlags.All);
                }
            }

            ContentView contentView = new ContentView
            {
                Margin = new Thickness(20),
                Content = absoluteLayout
            };
            contentView.SizeChanged += OnContentViewSizeChanged;

            Title = "Chessboard";
            Content = DemoChrome.Create(
                "Chessboard",
                "AbsoluteLayoutFlags.All makes position and size proportional. Each square is 1/8 of the board, and the board stays square as the page resizes.",
                contentView,
                cardBehind: true);
        }

        void OnContentViewSizeChanged(object sender, EventArgs e)
        {
            ContentView contentView = sender as ContentView;
            double boardSize = Math.Min(contentView.Width, contentView.Height);
            absoluteLayout.WidthRequest = boardSize;
            absoluteLayout.HeightRequest = boardSize;
        }
    }
}

