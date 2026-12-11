---
name: .NET MAUI - Local notifications
description: "This sample demonstrates how to implement local notifications in a .NET MAUI app."
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: platformintegration-local-notifications
---

# Local notifications

This sample demonstrates how to create and use a cross-platform interface to send and receive local notifications in a .NET Multi-platform App UI (.NET MAUI) app. Local notifications are alerts sent by apps installed on a device, often used for features such as calendar events, reminders, and location-based triggers.

![The local notifications page with a received notification on iOS, and on Android, in the light theme on the left and the dark theme on the right](images/localnotifications.png)

## What's in the sample

Each platform requires its own native code implementation to create, display, and consume local notifications. However, each platform implementation can be abstracted at the cross-platform layer so that there's a consistent API to send, schedule, and receive local notifications. The app runs on Android, iOS, and Mac Catalyst, in light and dark themes.

- **Send now**: **Create notification** sends a notification right away through `INotificationManagerService`.
- **Schedule in 10 seconds**: **Schedule notification** schedules a notification for 10 seconds from now.
- **Received**: Notifications that the app receives are listed below the two actions.
- **Platform implementations**: Each `Platforms` folder has its own `NotificationManagerService` that implements `INotificationManagerService`, and `MauiProgram.cs` registers it with dependency injection. On Android, scheduled notifications use `AlarmManager`; on iOS and Mac Catalyst, they use a `UNCalendarNotificationTrigger` with `UNUserNotificationCenter`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `LocalNotificationsDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build LocalNotificationsDemo/LocalNotificationsDemo.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios` or `net11.0-maccatalyst`.

## Notes

- The app asks for permission to show notifications: on Android 13 and later when the page appears, and on iOS and Mac Catalyst when the app starts. If you don't allow it, no notifications appear. Turn them on in the system Settings.
- On iOS and Mac Catalyst, a notification is received while the app is in the foreground. On Android, tap the notification to open the app and receive it.
- To see a scheduled notification on the lock screen or home screen, leave the app after you tap **Schedule notification**.

## Styling and assets

The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `LocalNotificationsDemo/Resources/Fonts`.

## Learn more

- [Local notifications](https://learn.microsoft.com/dotnet/maui/platform-integration/local-notifications)
