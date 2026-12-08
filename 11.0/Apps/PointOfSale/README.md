---
name: .NET MAUI - Point of Sale
description: Point of Sale application that demonstrates UI techniques for customizing a sidebar menu, tab bars, radio buttons, and more. The project features a desktop/tablet UI and a mobile UI.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
- dotnet-core
urlFragment: apps-pointofsale
---

# Point of Sale (Demo App)

This demo app, from [Focus on .NET Conf: MAUI](https://focus.dotnetconf.net), demonstrates various techniques for building a desktop and mobile app with .NET Multi-platform App UI (.NET MAUI) that takes advantage of native platform features and adapts to a wide range of device needs, all from a single codebase. You learn how to customize a Shell sidebar menu, tab bars, `RadioButton` controls, and more.

![The Point of Sale desktop UI on a Mac](https://user-images.githubusercontent.com/41873/183739194-0e19cb9c-71aa-490b-9e80-25ea1dc40ce0.png)

## What's in the sample

- **Desktop and tablet UI**: `AppShell` locks the Shell flyout open and replaces its content, through `Shell.FlyoutContentTemplate`, with a sidebar menu of `RadioButton` controls styled with a `ControlTemplate`. Selecting an item navigates with `Shell.Current.GoToAsync`.
- **Home**: `HomePage` shows category tabs made of `RadioButton` controls, dishes in a custom `HorizontalWrapLayout`, a `MenuBarItem` menu bar, and context menus. You drag a dish onto the order with `DragGestureRecognizer` and `DropGestureRecognizer`.
- **Dashboard**: `DashboardPage` draws a Microcharts chart in `ChartView`, an `SKCanvasView`.
- **Settings**: `SettingsPage` manages products. `AddProductView` closes when you press Escape, using Plugin.Maui.KeyListener.
- **Mobile UI**: On phones, `App` checks `DeviceInfo.Idiom` and uses `AppShellMobile`, with pages to sign in, view orders and order details, add a tip, pay, sign, choose a receipt, and scan a barcode.
- **Mobile features**: `TipPage` and `ReceiptPage` use `RadioButton` controls, `PayPage` plays a Lottie animation with `SKLottieView`, `SignaturePage` hosts a Blazor signature canvas in a `BlazorWebView`, and `ScanPage` reads barcodes with `CameraBarcodeReaderView` from ZXing.Net.Maui.

![The Point of Sale mobile UI](https://user-images.githubusercontent.com/41873/183740348-7f55d10d-8f79-4ee0-a71e-64b317cbd64f.png)

## Local testing

If you want to test the full functionality of this app locally for iOS, rename the `src/PointOfSale/Platforms/iOS/EntitlementsSample.plist` file to `Entitlements.plist`.

By doing so, you need a matching provisioning profile in your Apple Developer account for everything to work correctly.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `src/PointOfSale.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build src/PointOfSale/PointOfSale.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- This is NOT a complete application.
- The solution also contains `PointOfSale.API`, an ASP.NET Core Datasync service project.

## Credits

- Original design: [FoodOS food point of sale](https://www.uplabs.com/posts/foodos-food-point-of-sale)
- Various graphics: [mockup.graphics](https://mockup.graphics)
- [.NET MAUI](https://learn.microsoft.com/dotnet/maui)
- [CommunityToolkit.Mvvm](https://learn.microsoft.com/windows/communitytoolkit/mvvm/introduction)
- [CommunityToolkit.Maui](https://github.com/CommunityToolkit/Maui)
- [SkiaSharp and Lottie](https://github.com/mono/SkiaSharp.Extended)
- [Microcharts](https://github.com/microcharts-dotnet/Microcharts)
- [Ril.BlazorSignatureCanvas](https://github.com/ResourceWare/Ril.BlazorSignatureCanvas)

## Learn more

- [.NET MAUI Shell flyout](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/flyout)
- [RadioButton](https://learn.microsoft.com/dotnet/maui/user-interface/controls/radiobutton)
- [Drag and drop](https://learn.microsoft.com/dotnet/maui/fundamentals/gestures/drag-and-drop)
