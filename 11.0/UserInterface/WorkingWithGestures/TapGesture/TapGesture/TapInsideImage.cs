using System.Diagnostics;

namespace TapGesture
{
	public class TapInsideImage : ContentPage
	{
		int tapCount;
		readonly Label label;
		readonly Image image;

		public TapInsideImage()
		{
			image = new Image
			{
				Source = "monkey_face.png",
				WidthRequest = 160,
				HeightRequest = 160,
				HorizontalOptions = LayoutOptions.Center,
				VerticalOptions = LayoutOptions.Center,
			};

			// Frame the image with a tinted tile
			var imageBorder = new Border
			{
				Content = image,
				Style = AppResources.Style("TapTarget"),
				HorizontalOptions = LayoutOptions.Center,
				VerticalOptions = LayoutOptions.Center
			};

			var tapGestureRecognizer = new TapGestureRecognizer();
			tapGestureRecognizer.Tapped += OnTapGestureRecognizerTapped;
			image.GestureRecognizers.Add(tapGestureRecognizer);

			label = new Label
			{
				Text = "Tap the monkey to see the magic! ✨",
				Style = AppResources.Style("Value"),
				HorizontalOptions = LayoutOptions.Center,
				VerticalOptions = LayoutOptions.Center,
				HorizontalTextAlignment = TextAlignment.Center
			};

			var demo = new VerticalStackLayout
			{
				Spacing = 20,
				VerticalOptions = LayoutOptions.Center,
				Children =
				{
					imageBorder,
					label
				}
			};

			Content = DemoChrome.Create(
				"Image tap",
				"Tap the monkey: a TapGestureRecognizer on the Image swaps its Source on every tap.",
				demo);
		}

		async void OnTapGestureRecognizerTapped(object? sender, TappedEventArgs e)
		{
			tapCount++;
			
			// Add a subtle animation
			await image.ScaleToAsync(0.9, 100);
			await image.ScaleToAsync(1.0, 100);
			
			label.Text = tapCount == 1 
				? "Great! You tapped it once 🎉" 
				: $"Awesome! {tapCount} taps so far! 🚀";

			var imageSender = (Image)sender;

			// watch the monkey go from color to black&white!
			if (tapCount % 2 == 0) {
				imageSender.Source = "monkey_face.png";
			} else {
				imageSender.Source = "monkey_face_bw.png";
			}
			Debug.WriteLine ("image tapped: " + ((FileImageSource)imageSender.Source).File);
		}
	}
}

