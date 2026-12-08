namespace LoginNavigation;

public class MainPageCS : ContentPage
{
    public MainPageCS()
    {
        var toolbarItem = new ToolbarItem 
        {
            Text = "Logout"
        };
        toolbarItem.Clicked += OnLogoutButtonClicked;
        ToolbarItems.Add(toolbarItem);

        var todayHeader = new Label { Text = "Today", Style = AppResources.Style("SectionHeader") };
        SemanticProperties.SetHeadingLevel(todayHeader, SemanticHeadingLevel.Level2);

        Title = "Main Page";
        Content = DemoChrome.Create(
            "NavigationPage · InsertPageBefore",
            "Main Page",
            "The login page is no longer on the navigation stack, so there's no back button. Tap Logout to insert it before this page and pop back to it.",
            CreateWelcomeCard(),
            new Border
            {
                Style = AppResources.Style("Card"),
                Padding = new Thickness(16, 14),
                Content = new VerticalStackLayout
                {
                    Spacing = 14,
                    Children =
                    {
                        todayHeader,
                        CreateTodayItem(MaterialIcons.Event, "Blue", "Design review", "10:00 – 10:45 · Room 4"),
                        CreateTodayItem(MaterialIcons.TaskAlt, "Teal", "Write the release notes", "Due today"),
                        CreateTodayItem(MaterialIcons.Mail, "Orange", "3 unread messages", "From your team")
                    }
                }
            });
    }

    // Placeholder app content
    static Border CreateWelcomeCard()
    {
        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 12
        };
        grid.Add(new VerticalStackLayout
        {
            Spacing = 4,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                new Label { Text = "Welcome!", Style = AppResources.Style("Title2"), TextColor = Colors.White },
                new Label { Text = "You're signed in. Here's your day at a glance.", Style = AppResources.Style("Body"), TextColor = Color.FromArgb("#E6FFFFFF") }
            }
        });
        var image = new Image { Source = "dotnet_bot.png", HeightRequest = 64, Aspect = Aspect.AspectFit };
        SemanticProperties.SetDescription(image, "The .NET bots riding a rocket");
        grid.Add(image, 1, 0);

        return new Border
        {
            StrokeThickness = 0,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 24 },
            Padding = new Thickness(20, 18),
            Background = new LinearGradientBrush(
                [
                    new GradientStop(AppResources.Color("HeroStart"), 0),
                    new GradientStop(AppResources.Color("HeroMiddle"), 0.55f),
                    new GradientStop(AppResources.Color("HeroEnd"), 1)
                ],
                new Point(0, 0),
                new Point(1, 1)),
            Content = grid
        };
    }

    static View CreateTodayItem(string glyph, string accent, string title, string detail)
    {
        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 14
        };
        grid.Add(new Border
        {
            Style = AppResources.Style("IconTile"),
            Background = AppResources.Color(accent),
            Content = new Label { Text = glyph, Style = AppResources.Style("Icon"), FontSize = 22, TextColor = Colors.White }
        });
        grid.Add(new VerticalStackLayout
        {
            Spacing = 2,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                new Label { Text = title, Style = AppResources.Style("Headline") },
                new Label { Text = detail, Style = AppResources.Style("Caption") }
            }
        }, 1, 0);
        return grid;
    }

    async void OnLogoutButtonClicked(object? sender, EventArgs e)
    {
        App.IsUserLoggedIn = false;
        Navigation.InsertPageBefore(new LoginPageCS(), this);
        await Navigation.PopAsync();
    }
}
