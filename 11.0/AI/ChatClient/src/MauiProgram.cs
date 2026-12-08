using Microsoft.Extensions.Logging;
using SimpleChatClient.ViewModels;
using SimpleChatClient.Services;

namespace SimpleChatClient;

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
			});

		// Remove the native text field border (iOS, Mac Catalyst) and underline (Android); the chat composer draws its own field.
		Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoBorder", (handler, view) =>
		{
#if IOS || MACCATALYST
			handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#elif ANDROID
			handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#endif
		});

		// Register ViewModels
		builder.Services.AddSingleton<ChatViewModel>();

		// Register AI chat client (Foundry/OpenAI) from environment variables (desktop only)
#if WINDOWS || MACCATALYST
		builder.AddFoundryChatClient();
#endif

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
