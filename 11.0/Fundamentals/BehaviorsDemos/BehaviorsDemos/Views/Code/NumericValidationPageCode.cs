namespace BehaviorsDemos
{
	public class NumericValidationPageCode : ContentPage
	{
		public NumericValidationPageCode ()
		{
			Title = "Numeric validation";

			var entry = new Entry { Placeholder = "Enter a System.Double" };
			entry.Behaviors.Add (new NumericValidationBehavior ());

			var layout = new VerticalStackLayout {
				Spacing = 8,
				Children = {
					new Label {
						Text = "Red when the number isn't valid",
						Style = AppResources.Style ("Caption")
					},
					entry
				}
			};

			Content = DemoChrome.Create (
				"Behavior<T>",
				"Numeric validation",
				"A NumericValidationBehavior in the Entry's Behaviors collection checks every change. Type a number, then a letter: the text turns red.",
				layout);
		}
	}
}
