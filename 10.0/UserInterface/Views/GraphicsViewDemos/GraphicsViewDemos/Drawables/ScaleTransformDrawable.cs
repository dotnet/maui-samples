namespace GraphicsViewDemos.Drawables
{
    internal class ScaleTransformDrawable : IDrawable
    {
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.StrokeColor = App.PrimaryColor;
            canvas.StrokeSize = 4;
            canvas.StrokeDashPattern = new float[] { 2, 2 };
            canvas.FontColor = App.SecondaryColor;
            canvas.FontSize = 18;

            canvas.DrawRoundedRectangle(50, 50, 100, 24, 5);
            canvas.DrawString(".NET MAUI", 50, 50, 100, 24, HorizontalAlignment.Left, VerticalAlignment.Top);

            canvas.Scale(2, 2);
            canvas.DrawRoundedRectangle(50, 100, 100, 24, 5);
            canvas.DrawString(".NET MAUI", 50, 100, 100, 24, HorizontalAlignment.Left, VerticalAlignment.Top);
        }
    }
}
