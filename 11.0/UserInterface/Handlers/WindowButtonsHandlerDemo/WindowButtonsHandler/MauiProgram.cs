using Microsoft.Extensions.Logging;
using WindowButtonsHandler.Controls;
using WindowButtonsHandler.Handlers;

namespace WindowButtonsHandler
{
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

        // Register the custom window handler for Mac Catalyst
        builder.ConfigureMauiHandlers(handlers =>
        {
            handlers.AddHandler<CustomWindow, CustomWindowHandler>();
        });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
