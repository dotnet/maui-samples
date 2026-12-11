using Microsoft.Extensions.Logging;

namespace WorkingWithMaps;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("Inter-Regular.ttf", "InterRegular");
				fonts.AddFont("Inter-Medium.ttf", "InterMedium");
				fonts.AddFont("Inter-SemiBold.ttf", "InterSemiBold");
				fonts.AddFont("Inter-Bold.ttf", "InterBold");
				fonts.AddFont("MaterialIconsRound-Regular.otf", "MaterialIcons");
			})
			.UseMauiMaps()
			// Windows maps use Azure Maps and need a subscription key: replace the placeholder with your key.
			// Android reads its Google Maps key from Platforms/Android/AndroidManifest.xml instead.
			// iOS and Mac Catalyst use Apple Maps, which doesn't need a key.
			.ConfigureEssentials(essentials => essentials.UseMapServiceToken("INSERT_AZURE_MAPS_KEY_HERE"));

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
