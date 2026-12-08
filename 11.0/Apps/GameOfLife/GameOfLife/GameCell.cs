namespace GameOfLife
{
    class GameCell : BoxView
    {
        public int Row { get; set; }
        public int Col { get; set; }

        bool isAlive;
        public bool IsAlive
        {
            get
            {
                return isAlive;
            }
            set
            {
                if (isAlive != value)
                {
                    isAlive = value;
                    UpdateColor();
                }
            }
        }

        public event EventHandler Tapped;

        // Live and dead cell colors come in Light/Dark pairs from Resources/Styles/Colors.xaml.
        void UpdateColor()
        {
            string key = isAlive ? "LiveCell" : "DeadCell";
            this.SetAppThemeColor(ColorProperty, GetColor(key + "Light"), GetColor(key + "Dark"));
        }

        static Color GetColor(string key) =>
            Application.Current!.Resources.TryGetValue(key, out object value) ? (Color)value : Colors.Gray;

        public GameCell()
        {
            CornerRadius = 4;
            UpdateColor();

            TapGestureRecognizer tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += (sender, args) =>
            {
                Tapped?.Invoke(this, EventArgs.Empty);
            };
            GestureRecognizers.Add(tapGesture);
        }
    }
}
