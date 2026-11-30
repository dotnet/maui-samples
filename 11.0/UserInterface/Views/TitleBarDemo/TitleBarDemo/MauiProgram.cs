using Microsoft.Extensions.Logging;
#if IOS || MACCATALYST
using Microsoft.Maui.Platform;
#endif

namespace TitleBarDemo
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

#if IOS || MACCATALYST
            // UIKit applies a SearchBar's Background to the bar around the search field, and draws the
            // field with its own system fill (light in the light theme). Draw the field with the
            // SearchBar's Background instead, so the search field in the title bar keeps its opaque
            // color (see Resources/Styles/TitleBarStyles.xaml) on any bar color and in both themes.
            Microsoft.Maui.Handlers.SearchBarHandler.Mapper.AppendToMapping(nameof(ISearchBar.Background), (handler, view) =>
            {
                if (view.Background is SolidPaint { Color.Alpha: > 0 } paint)
                {
                    var fill = paint.Color.ToPlatform();
                    var field = new UIKit.UIGraphicsImageRenderer(new CoreGraphics.CGSize(36, 36)).CreateImage(context =>
                    {
                        fill.SetFill();
                        UIKit.UIBezierPath.FromRoundedRect(new CoreGraphics.CGRect(0, 0, 36, 36), 10).Fill();
                    }).CreateResizableImage(new UIKit.UIEdgeInsets(17, 17, 17, 17));

                    handler.PlatformView.BackgroundImage = new UIKit.UIImage();
                    handler.PlatformView.BarTintColor = UIKit.UIColor.Clear;
                    handler.PlatformView.SetSearchFieldBackgroundImage(field, UIKit.UIControlState.Normal);
                }
            });
#endif

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
