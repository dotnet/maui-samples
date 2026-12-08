namespace WorkingWithTriggers
{
    public partial class AdaptiveTriggerDemoPage : ContentPage
    {
        public AdaptiveTriggerDemoPage()
        {
            InitializeComponent();
        }

        // Shows the width the AdaptiveTrigger compares with MinWindowWidth.
        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);
            double windowWidth = Window?.Width ?? width;
            widthLabel.Text = $"Window width: {windowWidth:0} ({(windowWidth >= 800 ? "horizontal" : "vertical")})";
        }
    }
}
