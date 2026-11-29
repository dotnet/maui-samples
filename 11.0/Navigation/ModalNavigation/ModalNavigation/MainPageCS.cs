namespace ModalNavigation;

public class MainPageCS : ContentPage
{
    private CollectionView collectionView;
    private List<Contact> contacts = [];

    public MainPageCS()
    {
        SetupData();

        var header = DemoChrome.Header(
            "Modal navigation · PushModalAsync",
            new Label { Text = "Contacts" },
            "Tap a contact to show its details on a modal page. The app has no NavigationPage: PushModalAsync works from any page.");
        header.Padding = new Thickness(20, 16, 20, 12);

        collectionView = new CollectionView
        {
            ItemsSource = contacts,
            SelectionMode = SelectionMode.Single,
            Header = header,
            ItemTemplate = new DataTemplate(CreateContactView),
            Footer = new Border
            {
                Style = AppResources.Style("Hint"),
                Margin = new Thickness(20, 11, 20, 24),
                Content = new Label
                {
                    Text = "On Android, the system Back button or gesture also closes the modal page.",
                    Style = AppResources.Style("HintLabel")
                }
            }
        };
        collectionView.SelectionChanged += OnSelectionChanged;

        SafeAreaEdges = SafeAreaEdges.Container;
        Content = collectionView;
    }

    static View CreateContactView()
    {
        var nameLabel = new Label { Style = AppResources.Style("Headline") };
        nameLabel.SetBinding(Label.TextProperty, "Name");

        var occupationLabel = new Label { Style = AppResources.Style("Caption") };
        occupationLabel.SetBinding(Label.TextProperty, "Occupation");

        var chevron = new Label { Text = MaterialIcons.ChevronRight, Style = AppResources.Style("Icon") };
        chevron.SetAppThemeColor(Label.TextColorProperty,
            AppResources.Color("TextTertiaryLight"), AppResources.Color("TextTertiaryDark"));

        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 14
        };
        grid.Add(DemoChrome.Avatar(44, 16));
        grid.Add(new VerticalStackLayout
        {
            Spacing = 2,
            VerticalOptions = LayoutOptions.Center,
            Children = { nameLabel, occupationLabel }
        }, 1, 0);
        grid.Add(chevron, 2, 0);

        var root = new Grid
        {
            Padding = new Thickness(20, 5),
            Children =
            {
                new Border
                {
                    Style = AppResources.Style("Card"),
                    Padding = new Thickness(14, 12),
                    Content = grid
                }
            }
        };

        // Don't tint the selected item: the selection only opens the modal page.
        VisualStateManager.SetVisualStateGroups(root, new VisualStateGroupList
        {
            new VisualStateGroup
            {
                Name = "CommonStates",
                States =
                {
                    new VisualState { Name = "Normal" },
                    new VisualState
                    {
                        Name = "Selected",
                        Setters = { new Setter { Property = BackgroundProperty, Value = Brush.Transparent } }
                    }
                }
            }
        });

        return root;
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Contact contact)
        {
            var detailPage = new DetailPageCS
            {
                BindingContext = contact
            };
            collectionView.SelectedItem = null;
            await Navigation.PushModalAsync(detailPage);
        }
    }

    void SetupData()
    {
        contacts =
        [
            new Contact
            {
                Name = "Jane Doe",
                Age = 30,
                Occupation = "Developer",
                Country = "USA"
            },
            new Contact
            {
                Name = "John Doe",
                Age = 34,
                Occupation = "Tester",
                Country = "USA"
            },
            new Contact
            {
                Name = "John Smith",
                Age = 52,
                Occupation = "PM",
                Country = "UK"
            },
            new Contact
            {
                Name = "Kath Smith",
                Age = 55,
                Occupation = "Business Analyst",
                Country = "UK"
            },
            new Contact
            {
                Name = "Steve Smith",
                Age = 19,
                Occupation = "Junior Developer",
                Country = "UK"
            },
        ];
    }
}
