using DragAndDropGesture.Models;

namespace DragAndDropGesture
{
    public partial class MainPage : ContentPage
    {
        public ICommand NavigateCommand { get; private set; }

        public IReadOnlyList<DemoInfo> Demos { get; } =
        [
            new("Drag text", "A Label's text, dropped on an Entry", MaterialIcons.TextFields, typeof(TextDragDemoPage)),
            new("Drag an image", "Accept or reject a drop in DragOver", MaterialIcons.Image, typeof(ImageDragDemoPage)),
            new("Text data", "Set DataPackage.Text in DragStarting", MaterialIcons.Inventory2, typeof(DataPackageDemoPage)),
            new("Text data with commands", "DragStartingCommand and DropCommand", MaterialIcons.DataObject, typeof(DataPackageCommandDemoPage)),
            new("Custom data", "A Square in DataPackage.Properties", MaterialIcons.Category, typeof(CustomDataPackageDemoPage)),
            new("Custom data with commands", "A Square as the command parameter", MaterialIcons.Widgets, typeof(CustomDataPackageCommandDemoPage)),
        ];

        public MainPage()
        {
            InitializeComponent();

            NavigateCommand = new Command<Type>(
                async (Type pageType) =>
                {
                    Page page = (Page)Activator.CreateInstance(pageType);
                    await Navigation.PushAsync(page);
                });

            BindingContext = this;
        }
    }
}
