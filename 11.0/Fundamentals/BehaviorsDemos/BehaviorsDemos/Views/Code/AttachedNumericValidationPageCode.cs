namespace BehaviorsDemos
{
    public class AttachedNumericValidationPageCode : ContentPage
    {
        public AttachedNumericValidationPageCode()
        {
            Title = "Attached behavior";

            var entry = new Entry { Placeholder = "Enter a System.Double" };
            AttachedNumericValidationBehavior.SetAttachBehavior(entry, true);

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
                "Attached behavior",
                "Attached behavior",
                "Setting the AttachBehavior attached property hooks up TextChanged. Type a number, then a letter: the text turns red.",
                layout);
        }
    }
}
