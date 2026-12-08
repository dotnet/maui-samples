using System.Windows.Input;
using BehaviorsDemos.Models;

namespace BehaviorsDemos;

public partial class MainPage : ContentPage
{
    public ICommand NavigateCommand { get; private set; }

    public IReadOnlyList<DemoInfo> AttachedDemos { get; } =
    [
        new("Attached behavior", "A static class with an attached property", MaterialIcons.Link,
            typeof(AttachedNumericValidationPage), typeof(AttachedNumericValidationPageCode)),
    ];

    public IReadOnlyList<DemoInfo> BehaviorDemos { get; } =
    [
        new("Numeric validation", "A Behavior<Entry> subclass", MaterialIcons.Rule,
            typeof(NumericValidationPage), typeof(NumericValidationPageCode)),
        new("Behavior in a style", "A Style attaches the behavior with an attached property", MaterialIcons.Style,
            typeof(NumericValidationStylePage), typeof(NumericValidationStylePageCode)),
        new("Event to command", "Runs a command when the SelectionChanged event fires", MaterialIcons.TouchApp,
            typeof(EventToCommandBehaviorPage), typeof(EventToCommandBehaviorPageCode)),
    ];

    public IReadOnlyList<DemoInfo> PlatformDemos { get; } =
    [
        new("Platform behavior", "A PlatformBehavior<Image> that tints the native image view", MaterialIcons.Devices,
            typeof(PlatformBehaviorPage)),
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
