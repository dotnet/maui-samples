using PushNotificationsDemo.Services;

namespace PushNotificationsDemo
{
    public partial class MainPage : ContentPage
    {
        readonly INotificationRegistrationService _notificationRegistrationService;

        public MainPage(INotificationRegistrationService service)
        {
            InitializeComponent();

            _notificationRegistrationService = service;

            if (IsBackendConfigured)
            {
                ShowStatus("Ready", "Not registered", "Tap Register to send this device's push token to PushNotificationsAPI.");
                ShowCachedRegistrationAsync();
            }
            else
                ShowStatus("NotConfigured", "Setup needed", "The backend isn't configured yet. You can still tap Register to see the error it reports.");
        }

        // NotificationRegistrationService caches the push token after a successful registration,
        // so a cached token means this device was registered in an earlier session.
        async void ShowCachedRegistrationAsync()
        {
            try
            {
                var cachedToken = await SecureStorage.GetAsync(NotificationRegistrationService.CachedDeviceTokenKey);

                if (!string.IsNullOrWhiteSpace(cachedToken))
                    ShowStatus("Registered", "Registered", "This device can receive notifications. It was registered in an earlier session.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        static bool IsBackendConfigured =>
            Uri.TryCreate(Config.BackendServiceEndpoint, UriKind.Absolute, out _) && !Config.ApiKey.StartsWith('<');

#if ANDROID
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            PermissionStatus status = await Permissions.RequestAsync<Permissions.PostNotifications>();
        }
#endif

        void OnRegisterButtonClicked(object sender, EventArgs e)
        {
            ShowStatus("Working", "Registering…", "Contacting PushNotificationsAPI.");

            _notificationRegistrationService.RegisterDeviceAsync()
                .ContinueWith((task) =>
                {
                    if (task.IsFaulted)
                        ShowStatus("Failed", "Registration failed", task.Exception.InnerException?.Message);
                    else
                        ShowStatus("Registered", "Registered", $"This device can receive notifications. Registered at {DateTime.Now:t}.");

                    ShowAlert(task.IsFaulted ? task.Exception.Message : $"Device registered");
                });
        }

        void OnDeregisterButtonClicked(object sender, EventArgs e)
        {
            ShowStatus("Working", "Deregistering…", "Contacting PushNotificationsAPI.");

            _notificationRegistrationService.DeregisterDeviceAsync()
                .ContinueWith((task) =>
                {
                    if (task.IsFaulted)
                        ShowStatus("Failed", "Deregistration failed", task.Exception.InnerException?.Message);
                    else
                        ShowStatus("Deregistered", "Not registered", $"This device won't receive notifications. Deregistered at {DateTime.Now:t}.");

                    ShowAlert(task.IsFaulted ? task.Exception.Message : $"Device deregistered");
                });
        }

        void ShowAlert(string message)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                DisplayAlertAsync("Push notifications demo", message, "OK")
                    .ContinueWith((task) =>
                    {
                        if (task.IsFaulted)
                            throw task.Exception;
                    });
            });
        }

        // Reflects the latest result in the status card. The state names match the
        // visual states defined on statusCard in MainPage.xaml.
        void ShowStatus(string state, string title, string detail)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                statusTitleLabel.Text = title;
                statusDetailLabel.Text = detail;
                registerButton.IsEnabled = deregisterButton.IsEnabled = state != "Working";
                VisualStateManager.GoToState(statusCard, state);
            });
        }
    }
}
