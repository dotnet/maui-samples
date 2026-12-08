---
name: .NET MAUI - Push notifications using Azure Notification Hubs via a backend service
description: "This sample demonstrates how to use Azure Notification Hubs via a backend service to send push notifications to Android and iOS apps built with .NET MAUI."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: webservices-pushnotifications
---

# Push notifications using Azure Notification Hubs via a backend service

This sample demonstrates the use of Azure Notification Hubs via a backend service to send push notifications to Android and iOS apps built with .NET Multi-platform App UI (.NET MAUI). An ASP.NET Core Web API backend handles device registration for the client and initiates push notifications, using the [Microsoft.Azure.NotificationHubs](https://www.nuget.org/packages/Microsoft.Azure.NotificationHubs/) NuGet package.

![The registration status and how-it-works cards on iOS and Android, in the light theme on the left and the dark theme on the right](images/pushnotifications.png)

## What's in the sample

Push notifications deliver information from a backend system to a client app. Apple, Google, and other platforms each have their own Push Notification Service (PNS). Azure Notification Hubs enable you to centralize notifications across platforms, so that your backend app can communicate with a single hub, which takes care of distributing notifications to each PNS.

- **PushNotificationsDemo**: The .NET MAUI app for Android and iOS. It shows whether this device is registered (including a registration from an earlier session), the result of the last Register or Deregister request (including any error), and how a notification travels from the app to PushNotificationsAPI, Azure Notification Hubs, and FCM or APNs. Until you configure the backend, it shows a **Setup needed** status that explains what's missing.
- **PushNotificationsAPI**: The ASP.NET Core Web API backend. Its `NotificationsController` registers and deregisters device installations and sends notification requests through `NotificationHubService`.
- **Notifications**: Notifications appear in the notification center when the app is stopped or in the background. If a notification contains an action and is received while the app is in the foreground, or a notification is used to launch the app from the notification center, the app shows an alert that names the action, such as **ActionA action received**.

![Android push notification screenshot](Screenshots/push-notification-android.png "Android push notification screenshot")
![iOS push notification screenshot](Screenshots/push-notification-ios.png "iOS push notification screenshot")

In this sample, registration and de-registration is performed in response to user input, to allow this functionality to be explored and tested more easily. In a production app you would typically perform the registration and de-registration actions during the appropriate point in the app lifecycle, without requiring explicit user input.

## Requirements

To run this sample, you'll require:

- An [Azure account with an active subscription](https://azure.microsoft.com/free/dotnet/).
- A PC or Mac running the latest version of Visual Studio/Visual Studio Code with the .NET Multi-platform App UI development workload and the ASP.NET and web development workloads installed.

For Android, you must have:

- A developer unlocked physical device, or an emulator, running API 26+ with Google Play Services installed.

For iOS, you must have:

- An active Apple developer Account.
- A Mac running Xcode, along with a valid developer certificate installed into your Keychain.

Then, on iOS you should either have:

- An iOS 16+ simulator that runs in macOS 13+ on Mac computers with Apple silicon or T2 processors.

  OR

- A physical iOS device that's registered to your developer account (running iOS 15.0+).
- Your physical device registered in your Apple developer account, and associated with your certificate.
- A *.p12* or *.p8* development certificate installed in your keychain, allowing you to run an app on a physical device.

> [!NOTE]
> The iOS simulator supports remote notifications in iOS 16+ when running in macOS 13+ on Mac computers with Apple silicon or T2 processors. If you don't meet these hardware requirements you'll require an active Apple developer account and a physical device.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS.
1. Set up the backend service and the app. For full instructions for each of these steps, see [Send push notifications to .NET MAUI apps using Azure Notification Hubs via a backend service](https://learn.microsoft.com/dotnet/maui/data-cloud/push-notifications).

   1. Create a Firebase project.
   1. Register your iOS app for push notifications.
   1. Create an Azure Notification Hub.
   1. Configure the Azure Notification Hub to connect to an Apple Push Notification Service.
   1. Configure the Azure Notification Hub to connect to Firebase Cloud Messaging.
   1. Optionally publish the Web API backend service to Azure App Service as an API app.
   1. Use the [Secret Manager tool](https://learn.microsoft.com/aspnet/core/security/app-secrets#secret-manager) to set values for `NotificationHub:Name`, `NotificationHub:ConnectionString`, and `Authentication:ApiKey`. Alternatively, if you publish the backend service to Azure App Service, these keys and values should be added to the app settings for the API app.
   1. Update the mobile app config (*Config.cs* in the **PushNotificationsDemo** project) to use the api key and service endpoint values.
   1. Update the `<ApplicationId>` value in the project file (.csproj) to match the value you defined when creating your Firebase project, and when registering your iOS app for push notifications.
   1. Add your *google-services.json* file to the *Platforms/Android* folder of the **PushNotificationsDemo** project. The project file picks it up automatically with the `GoogleServicesJson` build action. Don't commit this file to source control. Without it, the app still starts, but registering on Android fails because there's no Firebase token.
   1. **For iOS entitlements**: The iOS entitlements file has been renamed to `Entitlements.plist.txt` to allow the sample to build without requiring a valid provisioning profile. For production deployment, rename this file back to `Entitlements.plist` and ensure you have proper iOS code signing configured.
   1. Ensure that the appropriate certificate and provisioning profile has been downloaded and is being used for bundle signing on iOS, if you intend to run the sample on a physical device.

1. Open `PushNotificationsDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build PushNotificationsDemo/PushNotificationsDemo.csproj -t:Run -f net11.0-android
   ```

   For iOS, use `net11.0-ios`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the light and dark color tokens and the styles the page uses.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The bell is a 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with its license file.

## Learn more

- [Send push notifications to .NET MAUI apps using Azure Notification Hubs via a backend service](https://learn.microsoft.com/dotnet/maui/data-cloud/push-notifications)
