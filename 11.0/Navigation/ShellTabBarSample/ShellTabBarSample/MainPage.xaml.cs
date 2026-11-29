namespace ShellTabBarSample;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		// Shell creates this page from the ContentTemplate of a ShellContent, which is inside a Tab of the TabBar.
		if (Parent is ShellContent content && content.Parent is Tab tab && tab.Parent is TabBar tabBar)
		{
			TitleLabel.Text = $"Tab {tab.Title}";
			TabIcon.Source = tab.Icon;
			PositionLabel.Text = $"Tab {tabBar.Items.IndexOf(tab) + 1} of {tabBar.Items.Count}";
			TabLabel.Text = $"Title=\"{tab.Title}\"";
			ShellContentLabel.Text = $"Route=\"{content.Route}\"";
		}
	}

	private void OnCounterClicked(object sender, EventArgs e)
	{
		count++;

		if (count == 1)
			CounterBtn.Text = $"Clicked {count} time";
		else
			CounterBtn.Text = $"Clicked {count} times";

		SemanticScreenReader.Announce(CounterBtn.Text);
	}
}
