---
name: .NET MAUI - BillingService
description: Cross-platform billing implementation for Android (Google Play Billing), iOS (StoreKit), Mac Catalyst (StoreKit), and Windows (Microsoft Store) using .NET MAUI with MVVM architecture.
page_type: sample
languages:
  - csharp
  - xaml
products:
  - dotnet-maui
urlFragment: cross-platform-billing-service
---

# BillingService

This .NET Multi-platform App UI (.NET MAUI) sample shows how to add in-app purchases with one interface and a store-specific implementation per platform: Google Play Billing on Android, StoreKit on iOS and Mac Catalyst, and the Microsoft Store on Windows.

![The license marketplace on iOS and Android, in the light theme on the left and the dark theme on the right](images/billingservice.png)

## What's in the sample

The app is a small license marketplace. It lists the products, shows their price and whether you own them, buys a product with the platform purchase flow, and restores earlier purchases. A shimmer placeholder shows while the billing service starts, and a "Store unavailable" view appears when no products load. The app supports light and dark themes.

- **Shared contract**: `Services/IBillingService.cs` defines initialize, get products, purchase, and restore.
- **Shared logic**: `Services/BaseBillingService.cs` holds the shared logic and the sample product catalog (`Team_license`, `Global_license`, and `Unlimited_license`).
- **Android**: `Services/BillingService.Android.cs` uses Google Play Billing Library 7 (`Xamarin.Android.Google.BillingClient`).
- **iOS and Mac Catalyst**: `Services/BillingService.iOS.cs` uses StoreKit 1 and is shared by iOS and Mac Catalyst.
- **Windows**: `Services/BillingService.Windows.cs` uses `Windows.Services.Store`.
- **Registration**: `BillingService.csproj` compiles only the implementation for the current target framework, and `MauiProgram.cs` registers it with dependency injection.
- **Products page**: `ViewModels/ProductsViewModel.cs` exposes the products and the purchase and restore commands to `Views/ProductsPage.xaml`.

Until the products exist in a store, the app shows the sample catalog from `BaseBillingService`, and Team License starts as owned so you can see the owned state. Purchases show an error until the store is set up.

## Set up the stores

Create three in-app products with the IDs `Team_license`, `Global_license`, and `Unlimited_license`, or change the IDs in `BaseBillingService.cs` to match your own products.

- **Android**: In [Google Play Console](https://play.google.com/console), create the products under **Monetize > In-app products**, upload a signed build to the internal testing track, and add license testers.
- **iOS and Mac Catalyst**: In [App Store Connect](https://appstoreconnect.apple.com/), create the products under **Features > In-App Purchases**, sign the Paid Applications Agreement, and test with a sandbox account on a device.
- **Windows**: In Partner Center, [create the products as add-ons](https://learn.microsoft.com/windows/apps/publish/publish-your-app/add-on/create-app-submission), associate the app with the Store in Visual Studio (**Project > Publish > Associate App with the Store**), and install the Store version to test.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Run the app from the sample folder:

   ```bash
   dotnet build BillingService/BillingService.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- For production apps, validate purchases and receipts on a server.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the light and dark color tokens and the styles the page uses.
- The loading placeholder is a [`SfShimmer`](https://help.syncfusion.com/maui-toolkit/shimmer/overview) from the [Syncfusion.Maui.Toolkit](https://www.nuget.org/packages/Syncfusion.Maui.Toolkit) package, with a custom view shaped like the product cards.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The product images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with their license file.

## Learn more

- [Google Play Billing](https://developer.android.com/google/play/billing)
- [Apple StoreKit](https://developer.apple.com/storekit/)
- [In-app purchases and trials for Windows apps](https://learn.microsoft.com/windows/uwp/monetize/in-app-purchases-and-trials)
- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
