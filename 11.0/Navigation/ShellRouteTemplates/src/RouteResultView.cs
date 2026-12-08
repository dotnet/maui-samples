using ShellRouteTemplates.Models;

namespace ShellRouteTemplates;

internal static class RouteResultView
{
	public static void Render(
		RouteExample? example,
		string? actualValue,
		Label formLabel,
		Label templateLabel,
		Label deliveryLabel,
		Label expectedLabel,
		Label actualLabel,
		Label statusLabel,
		Border statusPill)
	{
		statusPill.IsVisible = true;

		if (example is null)
		{
			statusLabel.Text = "FAIL: route case metadata was not delivered";
			statusPill.Background = AppResources.Color("DeepRose");
			return;
		}

		var normalizedActual = string.IsNullOrEmpty(actualValue)
			? RouteCatalog.NotSupplied
			: actualValue;
		var passed = normalizedActual == example.ExpectedValue;

		formLabel.Text = example.Form;
		templateLabel.Text = example.Template;
		deliveryLabel.Text = $"{example.Delivery}: {example.ParameterName}";
		expectedLabel.Text = example.ExpectedValue;
		actualLabel.Text = normalizedActual;
		statusLabel.Text = passed ? "PASS" : "FAIL";
		statusPill.Background = AppResources.Color(passed ? "DeepGreen" : "DeepRose");
	}
}
