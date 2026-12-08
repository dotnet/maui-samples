namespace RadioButtonDemos.Models;

// The demo pages shown on the home page, grouped by category.
public static class DemoCatalog
{
    public static List<DemoGroup> Groups { get; }

    static DemoCatalog()
    {
        var content = new DemoCategory("Content", AccentColor("Violet"));
        var grouping = new DemoCategory("Grouping", AccentColor("Blue"));
        var appearance = new DemoCategory("Appearance", AccentColor("Teal"));

        Groups =
        [
            new(content,
            [
                new("Text and images", "Set Content to a string or an Image", MaterialIcons.Image, typeof(BasicRadioButtonsPage), content),
                new("Content on each platform", "How string and View content render", MaterialIcons.Devices, typeof(RadioButtonsExplainedPage), content),
            ]),
            new(grouping,
            [
                new("Groups in XAML", "GroupName and RadioButtonGroup.GroupName", MaterialIcons.Code, typeof(GroupedRadioButtonsPage), grouping),
                new("Groups in code", "Build the same groups in C#", MaterialIcons.DataObject, typeof(GroupedRadioButtonsPageCode), grouping),
                new("Bind the selection", "Bind RadioButtonGroup.SelectedValue", MaterialIcons.Link, typeof(GroupedRadioButtonsViewModelPage), grouping),
            ]),
            new(appearance,
            [
                new("Visual states", "Style the Checked and Unchecked states", MaterialIcons.Palette, typeof(BasicRadioButtonsVisualStatePage), appearance),
                new("Control template", "Redefine the look with a ControlTemplate", MaterialIcons.DashboardCustomize, typeof(RadioButtonControlTemplatePage), appearance),
            ]),
        ];
    }

    public static int DemoCount => Groups.Sum(group => group.Demos.Count);

    static Color AccentColor(string key) =>
        Application.Current?.Resources.TryGetValue(key, out var value) == true && value is Color color
            ? color
            : Colors.Gray;
}

public class DemoCategory
{
    public DemoCategory(string name, Color accent)
    {
        Name = name;
        AccentBrush = new SolidColorBrush(accent);
    }

    public string Name { get; }
    public Brush AccentBrush { get; }
}

public class DemoInfo
{
    public DemoInfo(string title, string description, string glyph, Type pageType, DemoCategory category)
    {
        Title = title;
        Description = description;
        Glyph = glyph;
        PageType = pageType;
        Category = category;
    }

    public string Title { get; }
    public string Description { get; }
    public string Glyph { get; }
    public Type PageType { get; }
    public DemoCategory Category { get; }
}

public class DemoGroup
{
    public DemoGroup(DemoCategory category, List<DemoInfo> demos)
    {
        Category = category;
        Demos = demos;
    }

    public DemoCategory Category { get; }
    public List<DemoInfo> Demos { get; }
}
