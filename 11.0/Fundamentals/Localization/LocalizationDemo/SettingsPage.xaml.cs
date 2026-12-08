namespace LocalizationDemo;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
	}

    void OnRTLToggled(object sender, ToggledEventArgs e)
    {
        FlowDirection = e.Value ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
    }
}
