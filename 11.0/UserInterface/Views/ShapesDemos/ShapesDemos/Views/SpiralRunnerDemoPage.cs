namespace ShapesDemos.Views
{
    public class SpiralRunnerDemoPage : SpiralDemoPage
    {
        readonly IDispatcherTimer timer;

        public SpiralRunnerDemoPage()
        {
            SetHeader("Moving spiral", "The same spiral with a dashed stroke. A timer changes StrokeDashOffset, so the dashes move along the line.");

            polyline.StrokeDashArray.Add(4);
            polyline.StrokeDashArray.Add(2);
            double total = polyline.StrokeDashArray[0] + polyline.StrokeDashArray[1];

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromMilliseconds(15);
            timer.Tick += (s, e) =>
            {
                double secs = DateTime.Now.TimeOfDay.TotalSeconds;
                polyline.StrokeDashOffset = total * (secs % 1);
            };
        }

        // Run the timer only while the page is visible.
        protected override void OnAppearing()
        {
            base.OnAppearing();
            timer.Start();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            timer.Stop();
        }
    }
}
