using Microsoft.Maui.Controls.Shapes;

namespace WordPuzzle
{
    class GameSquare : ContentView
    {
        Label label;
        string normText, winText;

        // Retain current Row and Col position.
        public int Index { get; private set; }
        public int Row { get; set; }
        public int Col { get; set; }

        public GameSquare(char normChar, char winChar, int index)
        {
            this.Index = index;
            this.normText = normChar.ToString();
            this.winText = winChar.ToString();

            // A Border surrounding two Labels.
            label = new Label
            {
                Text = this.normText,
                FontFamily = "ArchivoBlack",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

#if MACCATALYST || WINDOWS
            double fontSize = 14;
#elif ANDROID || IOS
            double fontSize = 10;
#endif

            Label tinyLabel = new Label
            {
                Text = (index + 1).ToString(),
                FontFamily = "InterBold",
                FontSize = fontSize,
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.End
            };

            this.Padding = new Thickness(5);
            Border tile = new Border
            {
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = new CornerRadius(8)
                },
                Padding = new Thickness(6, 4),
                // A darker lower edge makes the tile look raised.
                Shadow = new Shadow
                {
                    Brush = Colors.Black,
                    Offset = new Point(0, 3),
                    Radius = 1,
                    Opacity = 0.35f
                },
                // The letter is centered, and the number sits in the lower-right corner.
                Content = new Grid
                {
                    label, tinyLabel
                }
            };
            this.Content = tile;

            // Tile colors come in Light/Dark pairs from Resources/Styles/Colors.xaml.
            tile.SetAppTheme<Brush>(Border.BackgroundProperty,
                new SolidColorBrush(GetColor("TileFaceLight")),
                new SolidColorBrush(GetColor("TileFaceDark")));
            label.SetAppThemeColor(Label.TextColorProperty, GetColor("TileInkLight"), GetColor("TileInkDark"));
            tinyLabel.SetAppThemeColor(Label.TextColorProperty, GetColor("TileNumberLight"), GetColor("TileNumberDark"));
        }

        static Color GetColor(string key) =>
            Application.Current!.Resources.TryGetValue(key, out object value) ? (Color)value : Colors.Gray;

        public async Task AnimateWinAsync(bool isReverse)
        {
            uint length = 150;
            await Task.WhenAll(this.ScaleToAsync(3, length), this.RotateToAsync(180, length));
            label.Text = isReverse ? normText : winText;
            await Task.WhenAll(this.ScaleToAsync(1, length), this.RotateToAsync(360, length));
            this.Rotation = 0;
        }

        public void SetLabelFont(double fontSize, FontAttributes attributes)
        {
            label.FontSize = fontSize;
            label.FontAttributes = attributes;
        }
    }
}
