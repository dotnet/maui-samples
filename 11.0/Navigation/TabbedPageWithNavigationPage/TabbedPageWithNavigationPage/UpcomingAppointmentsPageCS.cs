namespace TabbedPageWithNavigationPage
{
	public class UpcomingAppointmentsPageCS : ContentPage
	{
		public UpcomingAppointmentsPageCS ()
		{
			var button = new Button {
				Text = "Back",
				Style = AppResources.Style ("TonalButton")
			};
			button.Clicked += OnBackButtonClicked;

			Title = "Upcoming";
			Content = DemoChrome.Create (
				hasNavigationBar: true,
				"NavigationPage · PushAsync",
				"Upcoming",
				"PushAsync opened this page inside the Schedule tab, so the tab bar stays visible. Tap Back to pop it.",
				DemoChrome.AppointmentList ("Upcoming appointments", SampleData.Upcoming),
				button);
		}

		async void OnBackButtonClicked (object? sender, EventArgs e)
		{
			await Navigation.PopAsync ();
		}
	}
}
