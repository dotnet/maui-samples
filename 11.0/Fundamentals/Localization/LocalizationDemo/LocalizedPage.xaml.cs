using System.Globalization;

namespace LocalizationDemo;

public partial class LocalizedPage : ContentPage
{
	public LocalizedPage()
	{
		InitializeComponent();
		CultureLabel.Text = CultureInfo.CurrentUICulture.NativeName;
	}

	async void OnSettingsClicked(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new SettingsPage());
	}
}
