using Microsoft.Maui.Controls.Shapes;

namespace PhotoPuzzle
{
    class PhotoPuzzleTile : ContentView
    {
        public int Row { get; set; }
        public int Col { get; set; }

        // The tile's place in the solved puzzle, from 1 to 15
        public int Number { get; }

        // Show the number while the puzzle is shuffled, and hide it to show the whole picture
        public bool ShowNumber
        {
            get => numberBadge.IsVisible;
            set => numberBadge.IsVisible = value;
        }

        readonly Border numberBadge;

        public PhotoPuzzleTile(int row, int col, int number, ImageSource imageSource)
        {
            Row = row;
            Col = col;
            Number = number;

            Padding = new Thickness(2);
            SemanticProperties.SetDescription(this, $"Tile {number}");

            numberBadge = new Border
            {
                Background = Color.FromArgb("#B3000000"),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 7 },
                Padding = new Thickness(6, 1),
                Margin = new Thickness(4),
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.End,
                IsVisible = false,
                Content = new Label
                {
                    Text = number.ToString(),
                    FontFamily = "LilitaOne",
                    FontSize = 13,
                    TextColor = Colors.White
                }
            };

            // A rounded tile with its number in the lower-right corner
            Content = new Border
            {
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                Content = new Grid
                {
                    Children =
                    {
                        new Image
                        {
                            Source = imageSource,
                            Aspect = Aspect.Fill
                        },
                        numberBadge
                    }
                }
            };
        }
    }
}
