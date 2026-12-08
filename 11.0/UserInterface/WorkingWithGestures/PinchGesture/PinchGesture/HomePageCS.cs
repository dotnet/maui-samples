namespace PinchGesture
{
	public class HomePageCS : ContentPage
	{
		public HomePageCS()
		{
			Title = "Pinch to zoom";

			var grid = new Grid {
				Children = {
					new PinchToZoomContainer {
						Content = new Image { Source = ImageSource.FromFile("world_map.png") }
					}
				}
			};

			Content = DemoChrome.Create(
				"Pinch to zoom",
				"Pinch the map with two fingers: the PinchGestureRecognizer in PinchToZoomContainer zooms in where you pinch.",
				grid,
				"Pinch inward to zoom back out. To pinch in a simulator, hold Option (iOS) or Ctrl (Android) and drag; on a Mac, pinch on the trackpad.");
		}
	}
}
