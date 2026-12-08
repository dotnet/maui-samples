using Microsoft.Maui.Layouts;
using Microsoft.Maui.Dispatching;

namespace AbsoluteLayoutDemos.Views.Code
{
    public class SimpleOverlayDemoPage : ContentPage
    {
        ContentView overlay;
        ProgressBar progressBar;
        IDispatcherTimer timer;

        public SimpleOverlayDemoPage()
        {
            Button button = new Button { Text = "Simulate 5-second work item" };
            button.Clicked += OnButtonClicked;

            StackLayout stackLayout = new StackLayout
            {
                Margin = new Thickness(20),
                Children =
                {
                    new Label { Text = "This might be a page of UI objects except that the only functional UI object on the page is a Button." },
                    button
                }
            };
            AbsoluteLayout.SetLayoutBounds(stackLayout, new Rect(0, 0, 1, 1));
            AbsoluteLayout.SetLayoutFlags(stackLayout, AbsoluteLayoutFlags.All);

            progressBar = new ProgressBar
            {
                Margin = new Thickness(20),
                VerticalOptions = LayoutOptions.Center
            };

            overlay = new ContentView
            {
                IsVisible = false,
                Content = progressBar
            };
            overlay.SetAppTheme<Brush>(BackgroundProperty, Color.FromArgb("#C0F6F5FA"), Color.FromArgb("#C00F0E14"));
            AbsoluteLayout.SetLayoutBounds(overlay, new Rect(0, 0, 1, 1));
            AbsoluteLayout.SetLayoutFlags(overlay, AbsoluteLayoutFlags.All);

            AbsoluteLayout absoluteLayout = new AbsoluteLayout
            {
                Children =
                {
                    stackLayout,
                    overlay
                }
            };

            Title = "Simple overlay";
            Content = DemoChrome.Create(
                "Simple overlay",
                "Both children have layout bounds new Rect(0, 0, 1, 1) and AbsoluteLayoutFlags.All, so the semi-transparent overlay, added last, covers the content.",
                absoluteLayout);
        }

        void OnButtonClicked(object sender, EventArgs e)
        {
            // Show overlay with ProgressBar
            overlay.IsVisible = true;

            TimeSpan duration = TimeSpan.FromSeconds(5);
            DateTime now = DateTime.Now;

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(0.1);
            timer.Tick += (sender, e) =>
            {
                double progress = (DateTime.Now - now).TotalMilliseconds / duration.TotalMilliseconds;
                progressBar.Progress = progress;
                bool continueTimer = progress < 1;

                if (!continueTimer)
                {
                    overlay.IsVisible = false;
                    timer.Stop();
                }
            };
            timer.Start();
        }
    }
}

