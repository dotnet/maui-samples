using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace RefreshViewDemo
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        const int RefreshDuration = 2;
        int itemNumber = 1;
        readonly Random random;
        bool isRefreshing;
        bool isLoading;
        bool canRefresh = true;

        public bool IsRefreshing
        {
            get { return isRefreshing; }
            set
            {
                isRefreshing = value;
                OnPropertyChanged();
            }
        }

        public bool CanRefresh
        {
            get { return canRefresh; }
            set
            {
                canRefresh = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Item> Items { get; private set; }

        public ICommand RefreshCommand { get; }

        public MainPageViewModel()
        {
            random = new Random();
            Items = new ObservableCollection<Item>();
            RefreshCommand = new Command(async () => await RefreshItemsAsync());
            AddItems();
        }

        void AddItems()
        {
            for (int i = 0; i < 50; i++)
            {
                // A random hue with a fixed saturation and lightness range keeps the colors vivid.
                Color color = Color.FromHsla(random.NextDouble(), 0.65 + random.NextDouble() * 0.2, 0.5 + random.NextDouble() * 0.2);
                Items.Add(new Item
                {
                    Color = color,
                    TextColor = GetTextColor(color),
                    Name = $"Item {itemNumber++}"
                });
            }
        }

        // Picks black or white text, whichever has the higher WCAG contrast ratio with the background.
        static Color GetTextColor(Color background)
        {
            static double Linear(float c) => c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
            double luminance = 0.2126 * Linear(background.Red) + 0.7152 * Linear(background.Green) + 0.0722 * Linear(background.Blue);
            double whiteContrast = 1.05 / (luminance + 0.05);
            double blackContrast = (luminance + 0.05) / 0.05;
            return whiteContrast > blackContrast ? Colors.White : Colors.Black;
        }

        async Task RefreshItemsAsync()
        {
            // Turning off IsRefreshEnabled during a refresh resets IsRefreshing, so a new pull
            // could start a second refresh. Only one refresh runs at a time.
            if (isLoading)
                return;

            isLoading = true;
            IsRefreshing = true;
            await Task.Delay(TimeSpan.FromSeconds(RefreshDuration));
            AddItems();
            IsRefreshing = false;
            isLoading = false;
        }

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}
