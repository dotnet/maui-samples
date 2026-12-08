namespace WorkingWithTriggers
{
	public class NumericValidationTriggerAction : TriggerAction<Entry> 
	{
		protected override void Invoke (Entry entry)
		{
			double result;
			bool isValid = Double.TryParse (entry.Text, out result);
			// null falls back to the platform's default text color, which follows the light or dark theme
			entry.TextColor = isValid ? null : Colors.Red;
		}
	}
}

