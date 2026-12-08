# Sample README guide

Every sample README appears in two places: on GitHub, and in the [Microsoft Learn samples browser](https://learn.microsoft.com/samples/browse/?products=dotnet-maui). Learn copies the README into the [MicrosoftDocs/samples](https://github.com/MicrosoftDocs/samples/tree/main/dotnet/maui-samples) repository and renders it with its own Markdown pipeline, so a README that looks right on GitHub can break on Learn. Follow this guide so it works in both places.

## How Learn differs from GitHub

| README content | GitHub | Learn samples browser |
|---|---|---|
| `# Title` heading | Shown | Removed. Learn shows the front matter `name` as the title. |
| Front matter | Shown as a metadata table above the README | Not shown as a table. `name` becomes the title, and `description` appears on the browse card and as the page description. |
| Markdown image, `![alt](images/foo.png)` | Shown | Shown. Learn copies the file into the page's `media` folder, so file names must be unique within a sample. |
| HTML image, `<img src="images/foo.png">` | Shown | Broken. Learn doesn't rewrite or copy the relative path. |
| `<picture>` with `prefers-color-scheme` | Shown, follows the GitHub theme | Broken. Learn doesn't copy the `srcset` or `src` images, so they 404. Learn also shows HTML tags that aren't on its allowlist as literal text. That's confirmed for `<video>`, and likely for `<picture>`. |
| Relative links to files and folders | Work | Rewritten to GitHub URLs. |
| Card thumbnail | Not applicable | None. Browse cards show only the title, date, description, product, and language. |

Learn follows the operating system's light or dark theme unless the reader picks one, so an image must look good on both light and dark pages.

## Rules

- **Front matter.** Include `name`, `description`, `page_type: sample`, `languages`, `products`, and `urlFragment`.
  - `name` starts with `.NET MAUI - `.
  - `description` is one sentence of 150 characters or fewer.
  - `products` uses Learn product IDs, such as `dotnet-maui` and `dotnet-aspire`. Values such as `maui` and `dotnet-core` fail ingestion, and the sample doesn't publish.
  - `urlFragment` is lowercase and unique across the whole repository, including other version folders. If two READMEs share one, Learn rejects all but one. Today it keeps the `10.0` copy and rejects the `11.0` one.
- **Images.** Use Markdown image syntax, not HTML, and keep images in the sample's `images` folder.
  - Capture each screenshot in the light and dark themes, and keep both captures as `images/<name>-light.png` and `images/<name>-dark.png`.
  - Combine each pair into one image with [make_hero.py](make_hero.py), and name it after the pair without the `-light` or `-dark` suffix. The script puts the light capture on the left and the dark capture on the right, split along a diagonal, on a rounded card that reads well on light and dark pages. Show this composite in the README, not the separate captures.

    ```bash
    python3 eng/readme/make_hero.py images/foo-light.png images/foo-dark.png images/foo.png
    ```

  - Don't use `<picture>`, `<img>`, or other HTML in a README. Learn breaks them.

  - Use alt text that describes what the image shows, including the platforms and themes.
  - Don't write "the screenshots follow your GitHub theme". It isn't true on Learn.
- **Links.** Link to `https://learn.microsoft.com/dotnet/maui/...`, without a locale such as `en-us`. Don't use `docs.microsoft.com`.
- **Check.** Run [validate_readme.py](validate_readme.py) on the READMEs you change. It checks the front matter, image paths, relative links, HTML, and outdated wording.

    ```bash
    python3 eng/readme/validate_readme.py 11.0/UserInterface/ControlGallery/README.md
    ```

- **Tone.** Write for someone deciding whether to open the sample. Keep the summary short, and lead with what the reader gets.

## Template

Copy this template, replace the placeholders, and remove the optional sections you don't need.

~~~markdown
---
name: .NET MAUI - <Title>
description: <One sentence, 150 characters or fewer, that says what the sample shows.>
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: <area>-<sample>
---

# <Title>

<One or two sentences: what the sample is, and what you learn from it. Mention .NET Multi-platform App UI (.NET MAUI) and the main API.>

![<What the image shows, for example: The home page on iOS in the light theme and on Android in the dark theme>](images/<sample>.png)

## What's in the sample

- **<Feature or demo page>**: <What it shows, with the API in code formatting, such as `LongPressGestureRecognizer`.>
- **<Feature or demo page>**: <...>

<Optional: more screenshots, each one a light and dark composite in Markdown image syntax.>

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `<Sample>.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build <Project>/<Project>.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

<Optional: platform support, requirements, limitations, and setup steps such as API keys.>

## Styling and assets

<Optional: where the styles live, and the fonts and images the app bundles, with their licenses.>

## Learn more

- [<Documentation topic>](https://learn.microsoft.com/dotnet/maui/<path>)
~~~
