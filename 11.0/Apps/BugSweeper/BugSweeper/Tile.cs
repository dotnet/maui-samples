namespace BugSweeper
{
    enum TileStatus
    {
        Hidden,
        Flagged,
        Exposed
    }

    class Tile : Border
    {
        TileStatus tileStatus = TileStatus.Hidden;
        Label label;
        Image flagImage, bugImage;
        bool doNotFireEvent;

#if WINDOWS
        bool lastTapSingle;
        DateTime lastTapTime;
#endif

        public event EventHandler<TileStatus> TileStatusChanged;

        public int Row { get; private set; }
        public int Col { get; private set; }
        public bool IsBug { get; set; }
        public int SurroundingBugCount { get; set; }

        public TileStatus Status
        {
            get => tileStatus;
            set
            {
                if (tileStatus != value)
                {
                    tileStatus = value;

                    switch (tileStatus)
                    {
                        case TileStatus.Hidden:
                            this.Content = null;
                            break;

                        case TileStatus.Flagged:
                            this.Content = flagImage;
                            break;

                        case TileStatus.Exposed:
                            if (this.IsBug)
                                this.Content = bugImage;
                            else
                            {
                                this.Content = label;
                                label.Text = (this.SurroundingBugCount > 0) ? this.SurroundingBugCount.ToString() : " ";
                            }
                            break;
                    }

                    UpdateColors();

                    if (!doNotFireEvent && TileStatusChanged != null)
                        TileStatusChanged(this, tileStatus);
                }
            }
        }

        public Tile(int row, int col)
        {
            this.Row = row;
            this.Col = col;

            this.StrokeThickness = 0;
            this.Padding = 5;

            label = new Label
            {
                Text = " ",
                FontFamily = "TitanOne",
                FontSize = 22,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
            };

            flagImage = new Image { Source = ImageSource.FromFile("flag.png") };
            bugImage = new Image { Source = ImageSource.FromFile("ladybug.png") };

            UpdateColors();

            TapGestureRecognizer singleTap = new TapGestureRecognizer
            {
                NumberOfTapsRequired = 1
            };
            singleTap.Tapped += OnSingleTap;
            this.GestureRecognizers.Add(singleTap);

#if ANDROID || IOS || MACCATALYST
            TapGestureRecognizer doubleTap = new TapGestureRecognizer
            {
                NumberOfTapsRequired = 2
            };
            doubleTap.Tapped += OnDoubleTap;
            this.GestureRecognizers.Add(doubleTap);
#endif
        }

        // Hidden tiles are grass and exposed tiles are soil, in a checkerboard pattern.
        // The colors come in Light/Dark pairs from Resources/Styles/Colors.xaml.
        void UpdateColors()
        {
            string ground = tileStatus != TileStatus.Exposed ? "Grass" : this.IsBug ? "BugTile" : "Soil";
            string shade = (ground != "BugTile" && (this.Row + this.Col) % 2 == 1) ? "Alt" : "";
            this.SetAppTheme<Brush>(BackgroundProperty,
                new SolidColorBrush(GetColor(ground + shade + "Light")),
                new SolidColorBrush(GetColor(ground + shade + "Dark")));

            if (tileStatus == TileStatus.Exposed && this.SurroundingBugCount > 0)
            {
                string count = "Count" + this.SurroundingBugCount;
                label.SetAppThemeColor(Label.TextColorProperty, GetColor(count + "Light"), GetColor(count + "Dark"));
            }
        }

        static Color GetColor(string key) =>
            Application.Current!.Resources.TryGetValue(key, out object value) ? (Color)value : Colors.Gray;

        // Does not fire TileStatusChanged events.
        public void Initialize()
        {
            doNotFireEvent = true;
            this.Status = TileStatus.Hidden;
            this.IsBug = false;
            this.SurroundingBugCount = 0;
            doNotFireEvent = false;
        }

        void OnSingleTap(object sender, object args)
        {
#if WINDOWS
            // Simulate double tap on Windows
            if (lastTapSingle && DateTime.Now - lastTapTime < TimeSpan.FromMilliseconds(500))
            {
                OnDoubleTap(sender, args);
                lastTapSingle = false;
            }
            else
            {
                lastTapTime = DateTime.Now;
                lastTapSingle = true;
            }
#endif
            switch (this.Status)
            {
                case TileStatus.Hidden:
                    this.Status = TileStatus.Flagged;
                    break;

                case TileStatus.Flagged:
                    this.Status = TileStatus.Hidden;
                    break;

                case TileStatus.Exposed:
                    // Do nothing
                    break;
            }
        }

        void OnDoubleTap(object sender, object args)
        {
            this.Status = TileStatus.Exposed;
        }
    }
}
