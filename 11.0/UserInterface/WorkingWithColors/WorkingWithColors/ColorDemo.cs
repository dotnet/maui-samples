namespace WorkingWithColors;

public class ColorDemo : ContentPage
{
	public ColorDemo()
	{
		Title = "Colors in C#";
		
		var red = new Label { Text = "Red", BackgroundColor = Colors.Red, TextColor = Colors.White, Padding = 16 };
		var orange = new Label { Text = "Orange", BackgroundColor = Color.FromArgb("#FF6A00"), TextColor = Colors.White, Padding = 16 };
		var yellow = new Label { Text = "Yellow", BackgroundColor = Color.FromHsla(0.167, 1.0, 0.5, 1.0), TextColor = Colors.Black, Padding = 16 };
		var green = new Label { Text = "Green", BackgroundColor = Color.FromRgb(38, 127, 0), TextColor = Colors.White, Padding = 16 };
		var blue = new Label { Text = "Blue", BackgroundColor = Color.FromRgba(0, 38, 255, 255), TextColor = Colors.White, Padding = 16 };
		var indigo = new Label { Text = "Indigo", BackgroundColor = Color.FromRgb(0, 72, 255), TextColor = Colors.White, Padding = 16 };
		var violet = new Label { Text = "Violet", BackgroundColor = Color.FromHsla(0.82, 1, 0.25, 1), TextColor = Colors.White, Padding = 16 };

		// No TextColor: the text uses the theme's text color, because the page shows through.
		var transparent = new Label { Text = "Transparent", BackgroundColor = Colors.Transparent, Padding = 16 };
		var defaultColor = new Label { Text = "Default (Transparent)", BackgroundColor = Colors.Transparent, Padding = 16 };

		var primary = new Label {
			Text = "Primary (App Primary Color)",
			BackgroundColor = (Color)Application.Current.Resources["Primary"],
			TextColor = Colors.White,
			Padding = 16
		};
		var secondary = new Label {
			Text = "Secondary",
			BackgroundColor = (Color)Application.Current.Resources["Secondary"],
			TextColor = Colors.Black,
			Padding = 16
		};
		var tertiary = new Label {
			Text = "Tertiary",
			BackgroundColor = (Color)Application.Current.Resources["Tertiary"],
			TextColor = Colors.White,
			Padding = 16
		};
		var gray100 = new Label {
			Text = "Gray100",
			BackgroundColor = (Color)Application.Current.Resources["Gray100"],
			TextColor = Colors.Black,
			Padding = 16
		};
		var blueAccent = new Label {
			Text = "Blue100Accent",
			BackgroundColor = (Color)Application.Current.Resources["Blue100Accent"],
			TextColor = Colors.White,
			Padding = 16
		};

		var demo = new VerticalStackLayout
		{
			Spacing = 14,
			Children = {
				new Label {
					Text = "Different ways to create colors",
					Style = AppResources.Style("SectionHeader")
				},
				Swatch(red, "Colors.Red"),
				Swatch(orange, "Color.FromArgb(\"#FF6A00\")"),
				Swatch(yellow, "Color.FromHsla(0.167, 1.0, 0.5, 1.0)"),
				Swatch(green, "Color.FromRgb(38, 127, 0)"),
				Swatch(blue, "Color.FromRgba(0, 38, 255, 255)"),
				Swatch(indigo, "Color.FromRgb(0, 72, 255)"),
				Swatch(violet, "Color.FromHsla(0.82, 1, 0.25, 1)"),
				new Label {
					Text = "Special colors",
					Style = AppResources.Style("SectionHeader"),
					Margin = new Thickness(0, 10, 0, 0)
				},
				Swatch(transparent, "Colors.Transparent"),
				Swatch(defaultColor, "Colors.Transparent"),
				Swatch(primary, "Application.Current.Resources[\"Primary\"]"),
				Swatch(secondary, "Application.Current.Resources[\"Secondary\"]"),
				Swatch(tertiary, "Application.Current.Resources[\"Tertiary\"]"),
				Swatch(gray100, "Application.Current.Resources[\"Gray100\"]"),
				Swatch(blueAccent, "Application.Current.Resources[\"Blue100Accent\"]")
			}
		};

		Content = DemoChrome.Create(
			"Colors in C#",
			"Create colors in C# with the Colors class and the Color.From methods, or look them up in the app's resources.",
			demo);
	}

	// Shows a color label as a rounded tile, with the code that created its color underneath.
	static View Swatch(Label label, string code)
	{
		label.FontFamily = "InterSemiBold";

		return new VerticalStackLayout
		{
			Spacing = 6,
			Children = {
				new Border { Style = AppResources.Style("Swatch"), Content = label },
				new Label { Text = code, Style = AppResources.Style("Code") }
			}
		};
	}
}
