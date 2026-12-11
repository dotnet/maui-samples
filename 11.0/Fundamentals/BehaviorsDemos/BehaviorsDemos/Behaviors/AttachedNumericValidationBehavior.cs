namespace BehaviorsDemos
{
    public static class AttachedNumericValidationBehavior
    {
        public static readonly BindableProperty AttachBehaviorProperty =
            BindableProperty.CreateAttached("AttachBehavior", typeof(bool), typeof(AttachedNumericValidationBehavior), false, propertyChanged: OnAttachBehaviorChanged);

        public static bool GetAttachBehavior(BindableObject view)
        {
            return (bool)view.GetValue(AttachBehaviorProperty);
        }

        public static void SetAttachBehavior(BindableObject view, bool value)
        {
            view.SetValue(AttachBehaviorProperty, value);
        }

        static void OnAttachBehaviorChanged(BindableObject view, object oldValue, object newValue)
        {
            Entry entry = view as Entry;
            if (entry == null)
            {
                return;
            }

            bool attachBehavior = (bool)newValue;
            if (attachBehavior)
            {
                entry.TextChanged += OnEntryTextChanged;
            }
            else
            {
                entry.TextChanged -= OnEntryTextChanged;
            }
        }

        static void OnEntryTextChanged(object sender, TextChangedEventArgs args)
        {
            double result;
            bool isValid = double.TryParse(args.NewTextValue, out result);
            Entry entry = (Entry)sender;
            if (isValid)
            {
                // Remove the error color. null uses the default text color, which follows the theme.
                entry.RemoveBinding(Entry.TextColorProperty);
                entry.TextColor = null;
            }
            else
            {
                // A darker red in the light theme and a lighter red in the dark theme keep the
                // text readable (at least 4.5:1 contrast) in both themes.
                entry.SetAppThemeColor(Entry.TextColorProperty, Color.FromArgb("#B91C1C"), Color.FromArgb("#FCA5A5"));
            }
        }
    }
}
