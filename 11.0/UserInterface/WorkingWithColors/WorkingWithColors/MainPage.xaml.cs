using System.Windows.Input;
using WorkingWithColors.Models;

namespace WorkingWithColors;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();

		NavigateCommand = new Command<Type>(async pageType =>
		{
			var page = (Page)Activator.CreateInstance(pageType)!;
			await Navigation.PushAsync(page);
		});

		BindingContext = this;
	}

	public IReadOnlyList<DemoInfo> Demos { get; } =
	[
		new("Colors in C#", "Colors fields, Color.FromRgb, FromHsla, FromArgb, and app resources", MaterialIcons.Code, typeof(ColorDemo)),
		new("Colors in XAML", "Named colors, hex values, and colors in a ResourceDictionary", MaterialIcons.Palette, typeof(ColorsInXaml)),
	];

	public ICommand NavigateCommand { get; }
}
