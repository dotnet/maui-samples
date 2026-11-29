namespace ControlTemplateDemos.Models;

// A demo on the home page. Accent fills the card's icon tile.
public record DemoInfo(string Title, string Description, string Glyph, Type Page, Brush Accent);
