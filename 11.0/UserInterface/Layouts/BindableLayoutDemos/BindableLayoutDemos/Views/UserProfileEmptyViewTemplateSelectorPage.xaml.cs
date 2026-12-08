namespace BindableLayoutDemos.Views
{
    public partial class UserProfileEmptyViewTemplateSelectorPage : ContentPage
    {
        public UserProfileEmptyViewTemplateSelectorPage()
        {
            InitializeComponent();

            checkBox.CheckedChanged += (s, e) => SelectEmptyViewTemplate();
            SelectEmptyViewTemplate();
        }

        // BindableLayout.EmptyViewTemplate doesn't apply a DataTemplateSelector yet
        // (https://github.com/dotnet/maui/issues/40807), so ask the selector for the
        // template and set that DataTemplate instead.
        void SelectEmptyViewTemplate()
        {
            var selector = (DataTemplateSelector)Resources["AchievementsTemplateSelector"];
            BindableLayout.SetEmptyViewTemplate(achievementsStackLayout, selector.SelectTemplate(checkBox.IsChecked, achievementsStackLayout));
        }
    }
}
