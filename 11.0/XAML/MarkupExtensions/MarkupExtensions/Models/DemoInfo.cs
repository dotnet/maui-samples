namespace MarkupExtensions.Models;

// A demo on the home page. Tapping the card opens Page.
public record DemoInfo(string Title, string Description, string Glyph, Brush Accent, Type Page);
