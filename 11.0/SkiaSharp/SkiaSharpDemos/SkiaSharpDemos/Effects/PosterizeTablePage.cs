using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;

namespace SkiaSharpDemos.Effects
{
    public class PosterizeTablePage : ContentPage
    {
        SKBitmap bitmap = BitmapExtensions.LoadBitmapResource(
                            typeof(PosterizeTablePage),
                            "SkiaSharpDemos.Media.monkeyface.png");

        byte[] colorTable = new byte[256];
        byte[] identityTable = new byte[256];

        public PosterizeTablePage()
        {
            Title = "Posterize Table";

            // Create color tables. SkiaSharp 3 doesn't accept null for an
            // unchanged component, so pass a table that maps each value to itself.
            for (int i = 0; i < 256; i++)
            {
                colorTable[i] = (byte)(0xC0 & i);
                identityTable[i] = (byte)i;
            }

            SKCanvasView canvasView = new SKCanvasView();
            canvasView.PaintSurface += OnCanvasViewPaintSurface;
            Content = canvasView;
        }

        void OnCanvasViewPaintSurface(object sender, SKPaintSurfaceEventArgs args)
        {
            SKImageInfo info = args.Info;
            SKSurface surface = args.Surface;
            SKCanvas canvas = surface.Canvas;

            canvas.Clear();

            using (SKPaint paint = new SKPaint())
            {
                paint.ColorFilter =
                    SKColorFilter.CreateTable(identityTable, identityTable, colorTable, colorTable);

                canvas.DrawBitmap(bitmap, info.Rect, BitmapStretch.Uniform, paint: paint);
            }
        }
    }
}

