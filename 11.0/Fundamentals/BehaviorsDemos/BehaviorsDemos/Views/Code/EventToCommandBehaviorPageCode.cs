namespace BehaviorsDemos
{
    public class EventToCommandBehaviorPageCode : ContentPage
    {
        public EventToCommandBehaviorPageCode()
        {
            Title = "Event to command";
            BindingContext = new HomePageViewModel();

            var listView = new CollectionView { SelectionMode = SelectionMode.Single };
            listView.SetBinding(ItemsView.ItemsSourceProperty, static (HomePageViewModel vm) => vm.People);
            listView.ItemTemplate = new DataTemplate(() =>
            {
                var label = new Label { Padding = new Thickness(20, 14) };
                label.SetBinding(Label.TextProperty, static (Person person) => person.Name);
                return new Grid { Style = AppResources.Style("SelectableItem"), Children = { label } };
            });
            listView.Behaviors.Add(new EventToCommandBehavior
            {
                EventName = "SelectionChanged",
                Command = ((HomePageViewModel)BindingContext).OutputAgeCommand,
                Converter = new SelectedItemEventArgsToSelectedItemConverter()
            });

            var selectedItemLabel = new Label
            {
                Style = AppResources.Style("Headline"),
                Padding = new Thickness(20, 16)
            };
            selectedItemLabel.SetAppThemeColor(VisualElement.BackgroundColorProperty,
                AppResources.Color("SurfaceVariantLight"), AppResources.Color("SurfaceVariantDark"));
            selectedItemLabel.SetBinding(Label.TextProperty, static (HomePageViewModel vm) => vm.SelectedItemText, targetNullValue: "Nobody selected yet");
            var layout = new Grid
            {
                RowDefinitions = new RowDefinitionCollection
                {
                    new RowDefinition(GridLength.Star),
                    new RowDefinition(GridLength.Auto)
                }
            };
            layout.Add(listView, 0, 0);
            layout.Add(selectedItemLabel, 0, 1);

            Content = DemoChrome.CreateList(
                "EventToCommandBehavior",
                "Event to command",
                "The behavior turns the CollectionView's SelectionChanged event into a call to OutputAgeCommand. Select a person.",
                layout);
        }
    }
}
