namespace LocalNotificationsDemo
{
  public partial class App : Application
  {
      public App()
      {
          InitializeComponent();
      }

      protected override Window CreateWindow(IActivationState activationState)
      {
          // Resolve the page after App.xaml has loaded, so the page can use the app's styles.
          var mainPage = activationState.Context.Services.GetRequiredService<MainPage>();
          return new Window(new NavigationPage(mainPage));
      }
  }
}
