namespace RadioButtonDemos
{
    public partial class GroupedRadioButtonsPage : ContentPage
    {
        public GroupedRadioButtonsPage()
        {
            InitializeComponent();
        }

        void OnColorsRadioButtonCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            // CheckedChanged also fires for the RadioButton that's unchecked.
            if (!e.Value)
                return;

            RadioButton button = sender as RadioButton;
            colorLabel.Text = $"You have chosen: {button.Content}";
        }

        void OnFruitsRadioButtonCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (!e.Value)
                return;

            RadioButton button = sender as RadioButton;
            fruitLabel.Text = $"You have chosen: {button.Content}";
        }
    }
}
