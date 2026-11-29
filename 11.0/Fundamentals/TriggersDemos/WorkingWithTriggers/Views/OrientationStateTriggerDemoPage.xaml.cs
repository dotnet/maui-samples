namespace WorkingWithTriggers
{
    public partial class OrientationStateTriggerDemoPage : ContentPage
    {
        public OrientationStateTriggerDemoPage()
        {
            InitializeComponent();
        }

        // Shows the orientation the OrientationStateTrigger responds to.
        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);
            orientationLabel.Text = $"{DeviceDisplay.Current.MainDisplayInfo.Orientation} orientation";
        }
    }
}
