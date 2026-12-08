using System.Windows.Input;
using MarkupExtensions.Models;

namespace MarkupExtensions;

public partial class MainPage : ContentPage
{
	public ICommand NavigateCommand { get; private set; }

	public IReadOnlyList<DemoInfo> XamlDemos { get; } =
	[
		new("Static members", "x:Static reads a constant or static field", MaterialIcons.FormatSize,
			Accent("Violet"), typeof(StaticDemoPage)),
		new("Element references", "x:Reference binds to a named element", MaterialIcons.Link,
			Accent("Violet"), typeof(ReferenceDemoPage)),
		new("Types", "x:Type passes a Type to a command", MaterialIcons.Widgets,
			Accent("Violet"), typeof(TypeDemoPage)),
		new("Arrays", "x:Array fills a CollectionView with colors", MaterialIcons.DataArray,
			Accent("Violet"), typeof(ArrayDemoPage)),
		new("Null values", "x:Null clears a property set by a style", MaterialIcons.Block,
			Accent("Violet"), typeof(NullDemoPage)),
	];

	public IReadOnlyList<DemoInfo> MauiDemos { get; } =
	[
		new("Per-platform values", "OnPlatform sets a value for each platform", MaterialIcons.Devices,
			Accent("Teal"), typeof(OnPlatformDemoPage)),
		new("Per-idiom values", "OnIdiom sets a value for phone, tablet, and desktop", MaterialIcons.TabletAndroid,
			Accent("Teal"), typeof(OnIdiomDemoPage)),
		new("Font icons", "FontImageSource draws a font glyph as an image", MaterialIcons.EmojiSymbols,
			Accent("Teal"), typeof(FontImageDemoPage)),
		new("Theme-aware values", "AppThemeBinding picks a value for light or dark", MaterialIcons.DarkMode,
			Accent("Teal"), typeof(AppThemeBindingDemoPage)),
	];

	public IReadOnlyList<DemoInfo> CustomDemos { get; } =
	[
		new("HSL colors", "HslColorExtension implements IMarkupExtension<Color>", MaterialIcons.Palette,
			Accent("Orange"), typeof(HslColorDemoPage)),
	];

	public MainPage()
	{
		InitializeComponent();

		NavigateCommand = new Command<Type>(async (Type pageType) =>
		{
			Page page = (Page)Activator.CreateInstance(pageType);
			await Navigation.PushAsync(page);
		});

		BindingContext = this;
	}

	static Brush Accent(string colorKey) => new SolidColorBrush(AppResources.Color(colorKey));
}
