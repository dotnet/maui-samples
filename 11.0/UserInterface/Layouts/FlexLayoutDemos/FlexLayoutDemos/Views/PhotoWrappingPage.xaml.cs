namespace FlexLayoutDemos.Views
{
    public partial class PhotoWrappingPage : ContentPage
    {
        // 3D Fluent Emoji images in Resources/Images/Emoji
        static readonly string[] photos =
        {
            "sunrise_over_mountains.png", "snow_capped_mountain.png", "mount_fuji.png", "volcano.png",
            "desert.png", "desert_island.png", "beach_with_umbrella.png", "national_park.png",
            "camping.png", "sunset.png", "cityscape.png", "cityscape_at_dusk.png",
            "bridge_at_night.png", "night_with_stars.png", "milky_way.png", "rainbow.png",
            "water_wave.png", "cactus.png", "evergreen_tree.png", "sunflower.png",
            "tulip.png", "cherry_blossom.png", "hot_beverage.png", "cow.png"
        };

        public PhotoWrappingPage()
        {
            InitializeComponent();

            // Create an Image object for each bitmap
            foreach (string photo in photos)
            {
                Image image = new Image
                {
                    Source = photo,
                    HeightRequest = 100,
                    WidthRequest = 100
                };
                flexLayout.Children.Add(image);
            }
        }
    }
}
