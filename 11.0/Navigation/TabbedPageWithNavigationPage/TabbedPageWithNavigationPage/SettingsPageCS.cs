namespace TabbedPageWithNavigationPage
{
	public class SettingsPageCS : ContentPage
	{
		public SettingsPageCS ()
		{
			IconImageSource = "settings.png";
			Title = "Settings";

			var notificationsText = new VerticalStackLayout {
				VerticalOptions = LayoutOptions.Center,
				Children = {
					new Label { Text = "Notifications", Style = AppResources.Style ("Headline") },
					new Label { Text = "Alerts before appointments", Style = AppResources.Style ("Caption") }
				}
			};

			var settings = new Border {
				Style = AppResources.Style ("DemoSurface"),
				Padding = new Thickness (20, 10),
				Content = new VerticalStackLayout {
					Children = {
						CreateRow (MaterialIcons.Notifications, notificationsText, CreateSwitch ("Notifications", true)),
						CreateRow (MaterialIcons.Alarm, CreateTitle ("Default reminder"), CreateValue ("15 min")),
						CreateRow (MaterialIcons.ViewWeek, CreateTitle ("Week starts on"), CreateValue ("Monday")),
						CreateRow (MaterialIcons.Numbers, CreateTitle ("Show week numbers"), CreateSwitch ("Show week numbers", false))
					}
				}
			};

			Content = DemoChrome.Create (
				hasNavigationBar: false,
				"TabbedPage · ContentPage",
				"Settings",
				"Like Today, this tab is a ContentPage without a NavigationPage. Its IconImageSource is settings.png.",
				settings);
		}

		// An icon tile, the setting's text, and a trailing value or switch.
		static Grid CreateRow (string glyph, View text, View trailing)
		{
			var icon = new Label { Text = glyph, Style = AppResources.Style ("Icon"), FontSize = 20 };
			icon.SetAppThemeColor (Label.TextColorProperty, AppResources.Color ("OnPrimaryContainerLight"), AppResources.Color ("OnPrimaryContainerDark"));

			var tile = new Border {
				Style = AppResources.Style ("IconTile"),
				WidthRequest = 40,
				HeightRequest = 40,
				Content = icon
			};
			tile.SetAppTheme<Brush> (VisualElement.BackgroundProperty, AppResources.Color ("PrimaryContainerLight"), AppResources.Color ("PrimaryContainerDark"));

			var row = new Grid {
				ColumnDefinitions = {
					new ColumnDefinition (GridLength.Auto),
					new ColumnDefinition (GridLength.Star),
					new ColumnDefinition (GridLength.Auto)
				},
				ColumnSpacing = 14,
				Padding = new Thickness (0, 10)
			};
			row.Add (tile);
			row.Add (text, 1);
			row.Add (trailing, 2);
			return row;
		}

		static Label CreateTitle (string text) =>
			new Label { Text = text, Style = AppResources.Style ("Headline"), VerticalOptions = LayoutOptions.Center };

		static Label CreateValue (string text) =>
			new Label { Text = text, Style = AppResources.Style ("BodySecondary"), VerticalOptions = LayoutOptions.Center };

		static Switch CreateSwitch (string description, bool isToggled)
		{
			var toggle = new Switch { IsToggled = isToggled, VerticalOptions = LayoutOptions.Center };
			SemanticProperties.SetDescription (toggle, description);
			return toggle;
		}
	}
}
