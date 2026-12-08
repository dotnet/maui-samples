using Microsoft.Maui.Controls.Shapes;

namespace TapGesture
{
	public class TapInsideFrame : ContentPage
	{
		int tapCount;
		readonly Label label;
		readonly Border border;

		public TapInsideFrame()
		{
			border = new Border
			{
				Style = AppResources.Style("TapTarget"),
				Stroke = AppResources.Color("Violet"),
				StrokeThickness = 3,
				Padding = new Thickness(30, 40),
				HorizontalOptions = LayoutOptions.Center,
				VerticalOptions = LayoutOptions.Center,
				StrokeShape = new RoundRectangle
				{
					CornerRadius = new CornerRadius(15)
				},
				Content = new Label
				{
					Text = "Tap anywhere inside this border 🎯",
					Style = AppResources.Style("TapTargetLabel")
				}
			};

			var tapGestureRecognizer = new TapGestureRecognizer();
			tapGestureRecognizer.Tapped += OnTapGestureRecognizerTapped;
			border.GestureRecognizers.Add(tapGestureRecognizer);

			label = new Label
			{
				Text = "Ready to tap? Go ahead! 👆",
				Style = AppResources.Style("Value"),
				HorizontalOptions = LayoutOptions.Center,
				VerticalOptions = LayoutOptions.Center,
				HorizontalTextAlignment = TextAlignment.Center
			};

			var demo = new VerticalStackLayout
			{
				Spacing = 25,
				VerticalOptions = LayoutOptions.Center,
				Children =
				{
					border,
					label
				}
			};

			Content = DemoChrome.Create(
				"Border tap",
				"Tap anywhere inside the border: its TapGestureRecognizer counts the taps and changes the stroke color.",
				demo);
		}

		async void OnTapGestureRecognizerTapped(object? sender, TappedEventArgs e)
		{
			tapCount++;
			
			// Add animation feedback
			await border.ScaleToAsync(0.95, 100);
			await border.ScaleToAsync(1.0, 100);
			
			// Change border color based on tap count
			var colors = new[] { "#7C5CFF", "#F43F5E", "#0D9488", "#3B82F6", "#16A34A", "#F59E0B" };
			border.Stroke = Color.FromArgb(colors[tapCount % colors.Length]);
			
			label.Text = tapCount == 1 
				? "Perfect! First tap registered! 🎉" 
				: $"Fantastic! {tapCount} taps completed! 🌟";
		}
	}
}
