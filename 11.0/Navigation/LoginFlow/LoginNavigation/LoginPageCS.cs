namespace LoginNavigation;

public class LoginPageCS : ContentPage
{
    Entry usernameEntry, passwordEntry;
    Label messageLabel;

    public LoginPageCS()
    {
        var toolbarItem = new ToolbarItem 
        {
            Text = "Sign Up"
        };
        toolbarItem.Clicked += OnSignUpButtonClicked;
        ToolbarItems.Add(toolbarItem);

        messageLabel = new Label { Style = AppResources.Style("ErrorLabel") };
        usernameEntry = new Entry 
        {
            Placeholder = "username"	
        };
        passwordEntry = new Entry 
        {
            IsPassword = true,
            Placeholder = "password"
        };
        var loginButton = new Button 
        {
            Text = "Login",
            Margin = new Thickness(0, 12, 0, 0)
        };
        loginButton.Clicked += OnLoginButtonClicked;

        Title = "Login";
        Content = DemoChrome.Create(
            "NavigationPage · InsertPageBefore",
            "Login",
            "Log in to swap this page for the main page with InsertPageBefore and PopAsync. New here? Tap Sign Up.",
            new Border
            {
                Style = AppResources.Style("DemoSurface"),
                Content = new VerticalStackLayout
                {
                    Spacing = 8,
                    Children =
                    {
                        DemoChrome.FieldLabel("Username", first: true),
                        usernameEntry,
                        DemoChrome.FieldLabel("Password"),
                        passwordEntry,
                        loginButton,
                        messageLabel
                    }
                }
            },
            DemoChrome.Hint(MaterialIcons.Key, new Label
            {
                FormattedText = new FormattedString
                {
                    Spans =
                    {
                        new Span { Text = "Demo account: " },
                        new Span { Text = Constants.Username, FontFamily = "InterSemiBold" },
                        new Span { Text = " / " },
                        new Span { Text = Constants.Password, FontFamily = "InterSemiBold" }
                    }
                }
            }));
    }

    async void OnSignUpButtonClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new SignUpPageCS());
    }

    async void OnLoginButtonClicked(object? sender, EventArgs e)
    {
        var user = new User 
        {
            Username = usernameEntry.Text,
            Password = passwordEntry.Text
        };

        var isValid = AreCredentialsCorrect(user);
        if (isValid) 
        {
            App.IsUserLoggedIn = true;
            Navigation.InsertPageBefore(new MainPageCS(), this);
            await Navigation.PopAsync();
        } 
        else 
        {
            messageLabel.Text = "Login failed";
            passwordEntry.Text = string.Empty;
        }
    }

    bool AreCredentialsCorrect(User user)
    {
        return user.Username == Constants.Username && user.Password == Constants.Password;
    }
}
