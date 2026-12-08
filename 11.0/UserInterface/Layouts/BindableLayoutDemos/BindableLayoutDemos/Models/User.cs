using System.Collections.ObjectModel;
using System.ComponentModel;

namespace BindableLayoutDemos.Models
{
    public class User : INotifyPropertyChanged
    {
        ObservableCollection<string> observableAchievements;

        public string Username { get; set; }
        public string Email { get; set; }
        public IEnumerable<string> TopFollowers { get; set; }
        public IEnumerable<string> FavoriteTech { get; set; }
        public IEnumerable<string> Achievements { get; set; }

        // Raises PropertyChanged so a layout bound to it updates when the collection is set later.
        public ObservableCollection<string> ObservableAchievements
        {
            get => observableAchievements;
            set
            {
                observableAchievements = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ObservableAchievements)));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
