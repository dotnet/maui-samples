namespace WindowButtonsHandler
{
    // Looks up the colors and styles defined in Colors.xaml and Styles.xaml from C#.
    // AppResources.Color("Rose") in C# is the same as {StaticResource Rose} in XAML.
    public static class AppResources
    {
        public static Color Color(string key) => (Color)Get(key);

        public static Style Style(string key) => (Style)Get(key);

        static object Get(string key) =>
            Application.Current!.Resources.TryGetValue(key, out var value)
                ? value
                : throw new KeyNotFoundException($"No resource named '{key}' in Colors.xaml or Styles.xaml.");
    }
}
