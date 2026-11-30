namespace PanGesture
{
	public class HomePageCS : ContentPage
	{
		public HomePageCS ()
		{
			Title = "C#";
			IconImageSource = new FontImageSource { FontFamily = "MaterialIcons", Glyph = MaterialIcons.DataObject, Size = 24 };

			var viewport = new AbsoluteLayout {
				Children = {
					new PanContainer {
						Content = new Image {
							Source = ImageSource.FromFile ("jungle.png"),
							WidthRequest = 1024,
							HeightRequest = 768
						}
					}
				}
			};

			// PanContainer stops panning at App.ScreenWidth and App.ScreenHeight, so set them
			// to the size of the area the image is panned in.
			viewport.SizeChanged += (sender, e) => {
				App.ScreenWidth = viewport.Width;
				App.ScreenHeight = viewport.Height;
			};

			Content = DemoChrome.Create (
				"Pan to explore",
				"Drag the jungle: a PanGestureRecognizer pans the image. Can you find the three wise monkeys?",
				viewport,
				"Drag with one finger to explore. The image stops at its edges.");
		}
	}
}
