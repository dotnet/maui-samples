using IndicatorViewDemos.Controls;
using System.Reflection;

namespace IndicatorViewDemos.Views
{
    public partial class ConfigurableIndicatorViewPage : ContentPage
    {
        public ConfigurableIndicatorViewPage()
        {
            InitializeComponent();

            PopulateColorPickers();
        }

        void PopulateColorPickers()
        {
            List<string> colors = new List<string>();
            foreach (var field in typeof(Colors).GetFields(BindingFlags.Static | BindingFlags.Public))
            {
                if (field != null && !String.IsNullOrEmpty(field.Name))
                    colors.Add(field.Name);
            }
            // Start with colors that stand out against the page in the current theme.
            bool isDark = Application.Current?.RequestedTheme == AppTheme.Dark;
            indicatorColorPicker.ItemsSource = colors;
            indicatorColorPicker.SelectedItem = isDark ? nameof(Colors.DimGray) : nameof(Colors.Gray);
            selectedIndicatorColorPicker.ItemsSource = colors;
            selectedIndicatorColorPicker.SelectedItem = isDark ? nameof(Colors.Lavender) : nameof(Colors.DarkSlateBlue);
            maximumVisiblePicker.SelectedIndex = 0;
            indicatorSizePicker.SelectedIndex = 0;
        }

        void OnIndicatorColorChanged(object sender, EventArgs e)
        {
            Picker picker = (Picker)sender;

            string colorName = (string)picker.SelectedItem;
            FieldInfo colorField = typeof(Colors).GetRuntimeField(colorName);
            Color selectedColor = (Color)colorField.GetValue(null);

            if (picker == indicatorColorPicker)
            {
                indicatorView.IndicatorColor = selectedColor;
            }
            else
            {
                indicatorView.SelectedIndicatorColor = selectedColor;
            }
        }

        void OnIndicatorShapeChanged(object sender, EventArgs e)
        {
            indicatorView.IndicatorsShape = (IndicatorShape)(sender as EnumPicker).SelectedItem;
        }

        void OnMaximumVisibleChanged(object sender, EventArgs e)
        {
            indicatorView.MaximumVisible = Convert.ToInt32((sender as Picker).SelectedItem);
        }

        void OnIndicatorSizeChanged(object sender, EventArgs e)
        {
            indicatorView.IndicatorSize = Convert.ToDouble((sender as Picker).SelectedItem);
        }
    }
}
