namespace ShapesDemos.Controls;

// Shows a fixed-size drawing as large as it fits, so it works on any screen.
// Set WidthRequest and HeightRequest on the content to the size of the drawing. The shapes
// inside keep their original coordinates, and this view scales the whole drawing to fit.
public class ScaleToFitView : ContentView, ICrossPlatformLayout
{
    Size ICrossPlatformLayout.CrossPlatformMeasure(double widthConstraint, double heightConstraint)
    {
        // Measure the drawing at its full size.
        var size = Content is IView content
            ? content.Measure(double.PositiveInfinity, double.PositiveInfinity)
            : Size.Zero;

        if (size.Width <= 0 || size.Height <= 0)
        {
            return Size.Zero;
        }

        // Scale the drawing to fit the available space, keeping its aspect ratio. In a direction
        // without a limit, such as the height in a VerticalStackLayout, only shrink it to fit.
        double scale = Math.Min(
            double.IsFinite(widthConstraint) ? widthConstraint / size.Width : 1,
            double.IsFinite(heightConstraint) ? heightConstraint / size.Height : 1);

        return new Size(size.Width * scale, size.Height * scale);
    }

    Size ICrossPlatformLayout.CrossPlatformArrange(Rect bounds)
    {
        if (Content is View content && content.WidthRequest > 0 && content.HeightRequest > 0)
        {
            double width = content.WidthRequest;
            double height = content.HeightRequest;

            // Arrange the drawing at its full size in the center, then scale it around its center.
            ((IView)content).Arrange(new Rect(
                (bounds.Width - width) / 2,
                (bounds.Height - height) / 2,
                width,
                height));
            content.Scale = Math.Min(bounds.Width / width, bounds.Height / height);
        }

        return bounds.Size;
    }
}
