namespace WorkingWithMaps.Models;

// A demo on the home page. CodePage is null when the demo only has a XAML page.
public record DemoInfo(string Title, string Description, string Glyph, Type XamlPage, Type CodePage = null)
{
    public bool HasCodePage => CodePage is not null;
}
