namespace AbsoluteLayoutDemos.Models;

// A demo on the home page. Each demo has a XAML page and an equivalent C# page.
public record DemoInfo(string Title, string Description, string Glyph, Type XamlPage, Type CodePage);
