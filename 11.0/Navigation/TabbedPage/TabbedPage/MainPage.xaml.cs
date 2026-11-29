namespace TabbedPageSample;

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

		TitleLabel.Text = $"Tab {Title}";
		MainPageLabel.Text = $"Title=\"{Title}\", this page";

		// This page is the root page of a NavigationPage, and that NavigationPage is a tab of AppTabbedPage.
		if (Parent is NavigationPage tab && tab.Parent is TabbedPage tabbedPage)
		{
			TabIcon.Source = tab.IconImageSource;
			PositionLabel.Text = $"Tab {tabbedPage.Children.IndexOf(tab) + 1} of {tabbedPage.Children.Count}";
			NavigationPageLabel.Text = $"Title=\"{tab.Title}\", a tab of AppTabbedPage";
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
