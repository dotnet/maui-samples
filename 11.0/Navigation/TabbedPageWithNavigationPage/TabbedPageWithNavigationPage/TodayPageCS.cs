namespace TabbedPageWithNavigationPage
{
	public class TodayPageCS : ContentPage
	{
		public TodayPageCS ()
		{
			IconImageSource = "today.png";
			Title = "Today";
			Content = DemoChrome.Create (
				hasNavigationBar: false,
				"TabbedPage · ContentPage",
				"Today",
				"This tab is a plain ContentPage, so it has no navigation bar. The Schedule tab wraps its page in a NavigationPage.",
				DemoChrome.AppointmentList ("Today's appointments", SampleData.Today));
		}
	}
}
