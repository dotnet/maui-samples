namespace BehaviorsDemos
{
    public class NumericValidationStylePageCode : ContentPage
    {
        public NumericValidationStylePageCode()
        {
            Title = "Behavior in a style";

            var numericValidationStyle = new Style(typeof(Entry))
            {
                Setters =
                {
                    new Setter { Property = NumericValidationStyleBehavior.AttachBehaviorProperty, Value = true }
                }
            };

            var entry = new Entry { Placeholder = "Enter a System.Double", Style = numericValidationStyle };

            var layout = new VerticalStackLayout
            {
                Spacing = 8,
                Children = {
                    new Label {
                        Text = "Red when the number isn't valid",
                        Style = AppResources.Style("Caption")
                    },
                    entry
                }
            };

            Content = DemoChrome.Create(
                "Behavior<T> + Style",
                "Behavior in a style",
                "A Style sets an attached property that adds the behavior. Type a number, then a letter: the text turns red.",
                layout);
        }
    }
}
