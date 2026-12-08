namespace TabbedPageWithNavigationPage;

// The page chrome shared by the C# pages: a header with an eyebrow, title, and description,
// followed by the page's content. The XAML pages declare the same header in markup.
static class DemoChrome
{
	// Pages without a navigation bar, such as the Today and Settings tabs, get more space at the top.
	public static ScrollView Create(bool hasNavigationBar, string eyebrow, string title, string description, params View[] content)
	{
		var titleLabel = new Label { Text = title, Style = AppResources.Style("Title1") };
		SemanticProperties.SetHeadingLevel(titleLabel, SemanticHeadingLevel.Level1);

		var header = new VerticalStackLayout
		{
			Style = AppResources.Style("DemoHeader"),
			Children =
			{
				new Label { Text = eyebrow, Style = AppResources.Style("Eyebrow") },
				titleLabel,
				new Label { Text = description, Style = AppResources.Style("Lead") }
			}
		};

		var grid = new Grid { Style = AppResources.Style("DemoLayout") };
		if (!hasNavigationBar)
			grid.Padding = new Thickness(20, 20, 20, 24);
		grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		grid.Add(header);
		for (int i = 0; i < content.Length; i++)
		{
			grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
			grid.Add(content[i], 0, i + 1);
		}

		return new ScrollView { Content = grid };
	}

	// A card with a section header and a list of appointments.
	public static Border AppointmentList(string header, IEnumerable<Appointment> appointments)
	{
		var headerLabel = new Label { Text = header, Style = AppResources.Style("SectionHeader") };
		SemanticProperties.SetHeadingLevel(headerLabel, SemanticHeadingLevel.Level2);

		var list = new VerticalStackLayout();
		BindableLayout.SetItemsSource(list, appointments);
		BindableLayout.SetItemTemplate(list, new DataTemplate(CreateAppointmentRow));

		return new Border
		{
			Style = AppResources.Style("DemoSurface"),
			Content = new VerticalStackLayout { Spacing = 4, Children = { headerLabel, list } }
		};
	}

	// The C# equivalent of AppointmentTemplate in App.xaml.
	static Grid CreateAppointmentRow()
	{
		var when = new Label { FontFamily = "InterSemiBold", FontSize = 15 };
		when.SetBinding(Label.TextProperty, static (Appointment a) => a.When);

		var whenDetail = new Label { Style = AppResources.Style("Caption") };
		whenDetail.SetBinding(Label.TextProperty, static (Appointment a) => a.WhenDetail);

		var accent = new BoxView { WidthRequest = 4, CornerRadius = 2 };
		accent.SetBinding(BoxView.ColorProperty, static (Appointment a) => a.Accent);

		var title = new Label { Style = AppResources.Style("Headline") };
		title.SetBinding(Label.TextProperty, static (Appointment a) => a.Title);

		var detail = new Label { Style = AppResources.Style("Caption") };
		detail.SetBinding(Label.TextProperty, static (Appointment a) => a.Detail);

		var row = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition(60),
				new ColumnDefinition(GridLength.Auto),
				new ColumnDefinition(GridLength.Star)
			},
			ColumnSpacing = 12,
			Padding = new Thickness(0, 8)
		};
		row.Add(new VerticalStackLayout { VerticalOptions = LayoutOptions.Center, Children = { when, whenDetail } });
		row.Add(accent, 1);
		row.Add(new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center, Children = { title, detail } }, 2);
		return row;
	}
}
