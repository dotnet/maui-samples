namespace TabbedPageWithNavigationPage
{
	public class SchedulePageCS : ContentPage
	{
		public SchedulePageCS ()
		{
			var button = new Button {
				Text = "Upcoming Appointments"
			};
			button.Clicked += OnUpcomingAppointmentsButtonClicked;

			Title = "This Week";
			Content = DemoChrome.Create (
				"TabbedPage · NavigationPage",
				"Schedule",
				"This tab is a NavigationPage. Tap Upcoming Appointments to push a page onto this tab's navigation stack.",
				DemoChrome.AppointmentList ("This week's appointments", SampleData.ThisWeek),
				button);
		}

		async void OnUpcomingAppointmentsButtonClicked (object? sender, EventArgs e)
		{
			await Navigation.PushAsync (new UpcomingAppointmentsPage ());
		}
	}
}
