namespace PanGesture
{
	public partial class HomePage : ContentPage
	{
		public HomePage ()
		{
			InitializeComponent ();
		}

		// PanContainer stops panning at App.ScreenWidth and App.ScreenHeight, so set them
		// to the size of the area the image is panned in.
		void OnViewportSizeChanged (object? sender, EventArgs e)
		{
			var viewport = (View)sender!;
			App.ScreenWidth = viewport.Width;
			App.ScreenHeight = viewport.Height;
		}
	}
}
