using System.Windows.Input;
using WorkingWithFiles.Models;

namespace WorkingWithFiles;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        NavigateCommand = new Command<Type>(async pageType =>
        {
            var page = (Page)Activator.CreateInstance(pageType)!;
            await Navigation.PushAsync(page);
        });

        BindingContext = this;
    }

    public IReadOnlyList<DemoInfo> Demos { get; } =
    [
        new("Text file", "Read an embedded resource with GetManifestResourceStream", MaterialIcons.Description,
            typeof(LoadResourceTextPage)),
        new("XML file", "Deserialize an embedded resource with XmlSerializer", MaterialIcons.Code,
            typeof(LoadResourceXmlPage)),
        new("JSON file", "Deserialize an embedded resource with System.Text.Json", MaterialIcons.DataObject,
            typeof(LoadResourceJsonPage)),
        new("Save and load", "Write and read a file in FileSystem.AppDataDirectory", MaterialIcons.Save,
            typeof(SaveAndLoadTextPage)),
    ];

    public ICommand NavigateCommand { get; }
}
