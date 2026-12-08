using Microsoft.Maui.Controls.Shapes;

namespace ShapesDemos.Views
{
    public partial class SpiralDemoPage : ContentPage
    {
        protected Polyline polyline;

        public SpiralDemoPage()
        {
            InitializeComponent();

            polyline = new Polyline
            {
                Stroke = Brush.Blue,
                StrokeThickness = 3
            };
            canvas.Add(polyline);

            canvas.SizeChanged += OnCanvasSizeChanged;
        }

        // Lets a derived page, such as SpiralRunnerDemoPage, describe itself.
        protected void SetHeader(string title, string lead)
        {
            Title = titleLabel.Text = title;
            leadLabel.Text = lead;
        }

        void OnCanvasSizeChanged(object sender, EventArgs e)
        {
            double width = canvas.Width;
            double height = canvas.Height;

            if (width <= 0 || height <= 0)
            {
                return;
            }

            // Keep the outer turn inside the canvas.
            double radius = Math.Min(width / 2, height / 2) - polyline.StrokeThickness;
            Point center = new Point(width / 2, height / 2);

            PointCollection points = polyline.Points;
            polyline.Points = null;
            points.Clear();

            for (double angle = 0; angle < 3600; angle += 1)
            {
                double scaledRadius = radius * angle / 3600;
                double radians = Math.PI * angle / 180;
                double x = center.X + scaledRadius * Math.Cos(radians);
                double y = center.Y + scaledRadius * Math.Sin(radians);
                points.Add(new Point(x, y));
            }

            polyline.Points = points;
        }
    }
}
