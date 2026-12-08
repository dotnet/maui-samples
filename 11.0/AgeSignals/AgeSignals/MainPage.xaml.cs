
using AgeSignals.Models;
using AgeSignals.Services;
namespace AgeSignals;
public partial class MainPage : ContentPage
{
    private readonly IAgeSignalService _ageSignalService;
    public MainPage(IAgeSignalService ageSignalService)
    {
        InitializeComponent();
        _ageSignalService = ageSignalService;
        
        // Set platform information
        PlatformLabel.Text = _ageSignalService.GetPlatformName();
    }
    private async void OnCheckAgeClicked(object sender, EventArgs e)
    {
        try
        {
            // Show loading state
            CheckAgeButton.IsEnabled = false;
            CheckAgeButton.Text = "Verifying...";
            ResultBorder.IsVisible = false;
            var result = await _ageSignalService.RequestAgeVerificationAsync(13, null);
            // Show result border
            ResultBorder.IsVisible = true;
            ShowAgeRange(result);
            if (result.IsSuccess)
            {
                // Success state
                VisualStateManager.GoToState(ResultBorder, "Success");
                ResultTitleLabel.Text = "Age verification successful";
                ResultLabel.Text = "The user's age range meets the minimum age of 13.";
                ShowPlatformMessage(null);
            }
            else if (result.UserDeclined)
            {
                // User declined
                VisualStateManager.GoToState(ResultBorder, "Declined");
                ResultTitleLabel.Text = "User declined";
                ResultLabel.Text = result.ErrorMessage ?? "User chose not to share age information";
                ShowPlatformMessage(null);
            }
            else
            {
                // Error state
                VisualStateManager.GoToState(ResultBorder, "Unavailable");
                ResultTitleLabel.Text = "Verification unavailable";
                ResultLabel.Text = result.MinAge.HasValue
                    ? "The platform returned an age range, but it doesn't meet the minimum age of 13."
                    : "The platform couldn't return an age range. Check the requirements below, then try again on a supported device.";
                ShowPlatformMessage(result.ErrorMessage ?? "Unable to verify age");
            }
        }
        catch (Exception ex)
        {
            // Exception handling
            ResultBorder.IsVisible = true;
            RangePanel.IsVisible = false;
            VisualStateManager.GoToState(ResultBorder, "Unavailable");
            ResultTitleLabel.Text = "Error occurred";
            ResultLabel.Text = "Something went wrong while requesting the age range. Make sure the platform requirements below are met, then try again.";
            ShowPlatformMessage(ex.Message);
        }
        finally
        {
            // Reset button state
            CheckAgeButton.IsEnabled = true;
            CheckAgeButton.Text = "Verify age";
        }
    }

    // Shows the raw message from the platform below the explanation
    private void ShowPlatformMessage(string? message)
    {
        DetailPanel.IsVisible = !string.IsNullOrEmpty(message);
        DetailLabel.Text = message;
    }

    // Shows the age range, verification method, and user status when the platform returns a range
    private void ShowAgeRange(AgeVerificationResult result)
    {
        RangePanel.IsVisible = result.MinAge.HasValue;
        if (!result.MinAge.HasValue)
            return;

        MinAgeLabel.Text = result.MinAge.Value.ToString();
        MaxAgeLabel.Text = result.MaxAge.HasValue ? result.MaxAge.Value.ToString() : "∞";
        MethodLabel.Text = result.VerificationMethod.ToString();
        UserStatusRow.IsVisible = !string.IsNullOrEmpty(result.UserStatus);
        UserStatusLabel.Text = result.UserStatus;
    }
}
