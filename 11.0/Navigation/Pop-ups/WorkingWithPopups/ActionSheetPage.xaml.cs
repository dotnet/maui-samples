using System.Diagnostics;

namespace WorkingWithPopups
{
	public partial class ActionSheetPage : ContentPage
	{
		public ActionSheetPage ()
		{
			InitializeComponent ();
		}

		async void OnActionSheetSimpleClicked (object? sender, EventArgs e)
		{
			var action = await this.DisplayActionSheetAsync ("ActionSheet: Send to?", "Cancel", null, "Email", "Twitter", "Facebook");
			Debug.WriteLine ("Action: " + action);
			ShowResult (action);
		}

		async void OnActionSheetCancelDeleteClicked (object? sender, EventArgs e)
		{
			var action = await this.DisplayActionSheetAsync ("ActionSheet: SavePhoto?", "Cancel", "Delete", "Photo Roll", "Email");
			Debug.WriteLine ("Action: " + action);
			ShowResult (action);
		}

		void ShowResult (string? action)
		{
			resultLabel.Text = action is null or "Cancel" ? "Canceled, or dismissed without a choice." : $"Action: {action}";
		}
	}
}
