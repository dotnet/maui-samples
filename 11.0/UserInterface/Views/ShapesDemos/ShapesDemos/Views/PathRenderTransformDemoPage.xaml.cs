namespace ShapesDemos.Views
{
    public partial class PathRenderTransformDemoPage : ContentPage
    {
        bool? isWide;

        public PathRenderTransformDemoPage()
        {
            InitializeComponent();
        }

        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);

            // Leave room for the sliders on short screens, such as a phone in landscape.
            header.IsVisible = height >= 560;

            // On wide screens, show the sliders next to the path instead of below it.
            bool wide = width > height;
            if (wide == isWide)
            {
                return;
            }

            isWide = wide;
            layout.ColumnDefinitions = wide
                ? [new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)]
                : [];
            Grid.SetRow(sliders, wide ? 1 : 2);
            Grid.SetRowSpan(sliders, wide ? 2 : 1);
            Grid.SetColumn(sliders, wide ? 1 : 0);
        }
    }
}
