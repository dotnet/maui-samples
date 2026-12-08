namespace RefreshViewDemo;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);

		// In landscape, hide the hero so the RefreshView keeps enough height.
		hero.IsVisible = height >= width;
	}
}
