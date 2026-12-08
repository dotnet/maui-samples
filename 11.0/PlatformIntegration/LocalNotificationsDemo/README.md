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

Local notifications are alerts sent by apps installed on a device. Local notifications are often used for features such as:

- Calendar events
- Reminders
- Location-based triggers

Each platform requires its own native code implementation to create, display, and consume local notifications. However, each platform implementation can be abstracted at the cross-platform layer so that there's a consistent API to send, schedule, and receive local notifications in a .NET Multi-platform App UI (.NET MAUI) app.

This sample demonstrates how to create and use a cross-platform interface to send and receive local notifications in a .NET MAUI app. Its page has two actions: send a notification right away, or schedule one for 10 seconds from now. Notifications that the app receives are listed below the two actions. The app runs on Android, iOS, and Mac Catalyst, in light and dark themes.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/localnotifications-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/localnotifications-light.png">
  <img alt="The local notifications page with a received notification on iOS, and on Android" src="images/localnotifications-light.png">
</picture>

## Try it

- The app asks for permission to show notifications: on Android 13 and later when the page appears, and on iOS and Mac Catalyst when the app starts. If you don't allow it, no notifications appear. Turn them on in the system Settings.
- On iOS and Mac Catalyst, a notification is received while the app is in the foreground. On Android, tap the notification to open the app and receive it.
- To see a scheduled notification on the lock screen or home screen, leave the app after you tap **Schedule notification**.

The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `LocalNotificationsDemo/Resources/Fonts`.

For more information about this sample, see [Local notifications](https://learn.microsoft.com/dotnet/maui/platform-integration/local-notifications).
