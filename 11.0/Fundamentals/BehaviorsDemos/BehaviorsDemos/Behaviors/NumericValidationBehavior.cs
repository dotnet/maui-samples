namespace BehaviorsDemos
{
    public class NumericValidationBehavior : Behavior<Entry>
    {
        protected override void OnAttachedTo(Entry entry)
        {
            entry.TextChanged += OnEntryTextChanged;
            base.OnAttachedTo(entry);
        }

        protected override void OnDetachingFrom(Entry entry)
        {
            entry.TextChanged -= OnEntryTextChanged;
            base.OnDetachingFrom(entry);
        }

        void OnEntryTextChanged(object sender, TextChangedEventArgs args)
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

