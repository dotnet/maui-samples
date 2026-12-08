namespace ShellRouteTemplates;

public partial class App : Application
{
	readonly IServiceProvider services;

	public App(IServiceProvider services)
	{
		InitializeComponent();
		this.services = services;
	}

	// Resolve AppShell (and the MainPage it receives) only after InitializeComponent has
	// loaded the app resources, so the pages' StaticResource lookups succeed.
	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(services.GetRequiredService<AppShell>());
	}
}
