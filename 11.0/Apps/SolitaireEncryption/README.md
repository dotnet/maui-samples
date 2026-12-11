---
name: .NET MAUI - Solitaire Encryption
description: A C# port of the Solitaire encryption algorithm featured in Neal Stephenson's novel Cryptonomicon. The algorithm has been implemented in a .NET MAUI app for iOS, Android, Windows, and macOS (along with an xUnit test project containing the tests from the author's website).
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: solitaireencryption
---

# Solitaire Encryption

A C# port of the [Solitaire encryption algorithm](https://www.schneier.com/solitaire.html) by Bruce Schneier, featured in Neal Stephenson's novel [Cryptonomicon](https://en.wikipedia.org/wiki/Cryptonomicon), implemented in a .NET Multi-platform App UI (.NET MAUI) app for iOS, Android, Windows, and macOS. An xUnit test project contains the [tests from the author's website](https://www.schneier.com/code/sol-test.txt).

![Solitaire Encryption on iOS: encrypting and decrypting a message with the key FOO, in the light theme on the left and the dark theme on the right](images/solitaireencryption.png)

## How to use

Enter a message and a key, then tap **Encrypt**. To read an encrypted message, enter the ciphertext and the same key, then tap **Decrypt**. The result appears in groups of five letters.

## What's in the sample

- **Algorithm**: `PontifexSolitaire` in the `Algorithm` folder implements the cipher with the `Deck` and `Card` classes. The algorithm itself is based on a deck of cards, however you don't see this when using the app. For more info, check the source code or the [details of how it works](https://www.schneier.com/solitaire.html).
- **Page**: `SolitairePage.xaml` has `Entry` controls for the message, the key, and the result. Its **Encrypt** and **Decrypt** buttons handle the `Clicked` event in `SolitairePage.xaml.cs`, and the `Pad5` extension method in `DisplayExtensions.cs` splits the result into groups of five letters.
- **Tests**: `SolitaireEncryption.Tests` is an xUnit project with encryption, decryption, and display tests. The app project also targets `net11.0`, as a class library, so that the tests can reference it.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `SolitaireEncryption.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build SolitaireEncryption/SolitaireEncryption.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

1. To run the tests, run this command from the sample folder:

   ```bash
   dotnet test SolitaireEncryption.Tests/SolitaireEncryption.Tests.csproj
   ```

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes.
- The app uses the [Special Elite](https://fonts.google.com/specimen/Special+Elite) (Apache License 2.0) and [Inter](https://rsms.me/inter/) (SIL Open Font License) typefaces. Their license files are in `Resources/Fonts`.
- The joker card is [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Resources/Images/FluentEmoji-LICENSE.txt`).

## Learn more

- [Entry](https://learn.microsoft.com/dotnet/maui/user-interface/controls/entry)
- [Button](https://learn.microsoft.com/dotnet/maui/user-interface/controls/button)
