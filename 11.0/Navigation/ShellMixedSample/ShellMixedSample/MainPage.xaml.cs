namespace ShellMixedSample;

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

		// Shell shows this page as the content of a ShellContent, inside a Tab (ShellSection),
		// inside a FlyoutItem (ShellItem).
		if (Parent is ShellContent content && content.Parent is ShellSection tab && tab.Parent is ShellItem item)
		{
			ContextLabel.Text = $"{item.Title} · {tab.Title}";
			TitleLabel.Text = $"Page {content.Title}";
			FlyoutItemLabel.Text = item.Title;
			TabLabel.Text = tab.Title;
			ShellContentLabel.Text = content.Title;
			RouteLabel.Text = $"ShellContent · route {content.Route}";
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

