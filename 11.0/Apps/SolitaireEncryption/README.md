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

A C# port of the [Solitaire encryption algorithm](https://www.schneier.com/solitaire.html) by Bruce Schneier, featured in Neal Stephenson's novel [Cryptonomicon](https://en.wikipedia.org/wiki/Cryptonomicon). The algorithm has been implemented in a .NET MAUI app for iOS, Android, Windows, and macOS, along with an xUnit test project containing the [tests from the author's website](https://www.schneier.com/code/sol-test.txt). The algorithm itself is based on a deck of cards, however you don't see this when using the app; for more info check the source code or the [details of how it works](https://www.schneier.com/solitaire.html). The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/solitaireencryption-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/solitaireencryption-light.png">
  <img alt="Solitaire Encryption on iOS: encrypting and decrypting a message with the key FOO" src="images/solitaireencryption-light.png">
</picture>

Enter a message and a key, then tap **Encrypt**. To read an encrypted message, enter the ciphertext and the same key, then tap **Decrypt**. The result appears in groups of five letters.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes.
- The app uses the [Special Elite](https://fonts.google.com/specimen/Special+Elite) (Apache License 2.0) and [Inter](https://rsms.me/inter/) (SIL Open Font License) typefaces. Their license files are in `Resources/Fonts`.
- The joker card is [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License, see `Resources/Images/FluentEmoji-LICENSE.txt`).
