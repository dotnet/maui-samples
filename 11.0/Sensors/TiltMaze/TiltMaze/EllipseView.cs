using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;

namespace TiltMaze;

public class EllipseView : GraphicsView, IDrawable
{
    public static readonly BindableProperty ColorProperty =
        BindableProperty.Create(
            nameof(Color),
            typeof(Color),
            typeof(EllipseView),
            Colors.Transparent,
            propertyChanged: (bindable, oldValue, newValue) =>
            {
                if (bindable is EllipseView ev)
                    ev.Invalidate();
            });

    public Color Color
    {
        set { SetValue(ColorProperty, value); }
        get { return (Color)GetValue(ColorProperty); }
    }

    // An optional highlight color, drawn as a radial gradient from the upper left. A light
    // highlight makes the ellipse look like a glossy ball, and a dark one makes it look like a hole.
    public static readonly BindableProperty HighlightColorProperty =
        BindableProperty.Create(
            nameof(HighlightColor),
            typeof(Color),
            typeof(EllipseView),
            null,
            propertyChanged: (bindable, oldValue, newValue) =>
            {
                if (bindable is EllipseView ev)
                    ev.Invalidate();
            });

    public Color? HighlightColor
    {
        set { SetValue(HighlightColorProperty, value); }
        get { return (Color?)GetValue(HighlightColorProperty); }
    }

    public EllipseView()
    {
        Drawable = this;
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (HighlightColor is null)
        {
            canvas.FillColor = Color;
        }
        else
        {
            canvas.SetFillPaint(new RadialGradientPaint
            {
                Center = new Point(0.35, 0.3),
                Radius = 0.75,
                GradientStops =
                [
                    new PaintGradientStop(0, HighlightColor),
                    new PaintGradientStop(0.45f, Color),
                    new PaintGradientStop(1, Color.WithLuminosity(Color.GetLuminosity() * 0.6f))
                ]
            }, dirtyRect);
        }
        canvas.FillEllipse(dirtyRect);
    }
}
