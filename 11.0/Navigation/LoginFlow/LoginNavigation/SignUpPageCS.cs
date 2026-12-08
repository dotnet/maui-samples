namespace LoginNavigation;

public class SignUpPageCS : ContentPage
{
    Entry usernameEntry, passwordEntry, emailEntry;
    Label messageLabel;

    public SignUpPageCS()
    {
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
        emailEntry = new Entry
        {
            Keyboard = Keyboard.Email,
            Placeholder = "name@example.com"
        };
        var signUpButton = new Button 
        {
            Text = "Sign Up",
            Margin = new Thickness(0, 12, 0, 0)
        };
        signUpButton.Clicked += OnSignUpButtonClicked;

        Title = "Sign Up";
        Content = DemoChrome.Create(
            "NavigationPage · PopToRootAsync",
            "Sign Up",
            "Create an account to sign in. The app inserts the main page at the root of the stack, then pops to it.",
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
                        DemoChrome.FieldLabel("Email address"),
                        emailEntry,
                        signUpButton,
                        messageLabel
                    }
                }
            },
            DemoChrome.Hint(MaterialIcons.Info, new Label
            {
                Text = "Any username and password work, as long as the email address contains @."
            }));
    }

    async void OnSignUpButtonClicked(object? sender, EventArgs e)
    {
        var user = new User() 
        {
            Username = usernameEntry.Text,
            Password = passwordEntry.Text,
            Email = emailEntry.Text
        };

        // Sign up logic goes here

        var signUpSucceeded = AreDetailsValid(user);
        if (signUpSucceeded) 
        {
            var rootPage = Navigation.NavigationStack.FirstOrDefault();
            if (rootPage != null) 
            {
                App.IsUserLoggedIn = true;
                Navigation.InsertPageBefore(new MainPageCS(), Navigation.NavigationStack.First());
                await Navigation.PopToRootAsync();
            }
        } 
        else 
        {
            messageLabel.Text = "Sign up failed";
        }
    }

    bool AreDetailsValid(User user)
    {
        return (!string.IsNullOrWhiteSpace(user.Username) && 
                !string.IsNullOrWhiteSpace(user.Password) && 
                !string.IsNullOrWhiteSpace(user.Email) && 
                user.Email.Contains("@"));
    }
}
