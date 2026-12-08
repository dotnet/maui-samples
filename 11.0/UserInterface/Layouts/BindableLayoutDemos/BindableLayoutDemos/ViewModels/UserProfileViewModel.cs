using BindableLayoutDemos.Models;

namespace BindableLayoutDemos.ViewModels
{
    public class UserProfileViewModel
    {
        public User User { get; }

        public User UserWithoutAchievements { get; }

        public UserProfileViewModel()
        {
            User = new User
            { 
                Username = "davidortinau",
                Email = "daortin@microsoft.com",
                TopFollowers = new string[]
                {
                    "woman_curly_hair.png",
                    "man_beard.png",
                    "woman_red_hair.png",
                    "person_blonde_hair.png",
                    "old_woman.png",
                    "woman_technologist.png",
                },
                FavoriteTech = new string[]
                {
                    ".NET MAUI", "C#", "XAML", "SkiaSharp", "Azure"
                },
                Achievements = new string[]
                {
                    "trophy.png", "sports_medal.png", "glowing_star.png"
                }
            };

            UserWithoutAchievements = new User
            {
                Username = User.Username,
                Email = User.Email,
                TopFollowers = User.TopFollowers,
                FavoriteTech = User.FavoriteTech
            };
        }
    }
}
