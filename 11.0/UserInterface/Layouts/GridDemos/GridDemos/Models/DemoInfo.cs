namespace GridDemos.Models;

// A demo on the home page. Most demos have a XAML page and an equivalent C# page;
// demos that only have a XAML page leave CodePage null.
public record DemoInfo(string Title, string Description, string Glyph, Type XamlPage, Type CodePage = null)
{
    public bool HasCodePage => CodePage is not null;
}
