namespace WorkingWithTriggers
{
    public partial class DeviceStateTriggerDemoPage : ContentPage
    {
        public DeviceStateTriggerDemoPage()
        {
            InitializeComponent();
            platformLabel.Text = $"Running on {DeviceInfo.Platform}";
        }
    }
}
