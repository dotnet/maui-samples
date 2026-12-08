using CommunityToolkit.Mvvm.Messaging;

namespace DragAndDropGesture
{
    public partial class CustomDataPackageCommandDemoPage : ContentPage
    {
        public CustomDataPackageCommandDemoPage()
        {
            InitializeComponent();
        }

        // The view model sends a Message when something is dropped.
        protected override void OnAppearing()
        {
            base.OnAppearing();

            WeakReferenceMessenger.Default.Register<Message>(this, (recipient, message) =>
            {
                DisplayAlertAsync(message.Title, message.Content, "OK");
            });
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            WeakReferenceMessenger.Default.Unregister<Message>(this);
        }
    }
}
