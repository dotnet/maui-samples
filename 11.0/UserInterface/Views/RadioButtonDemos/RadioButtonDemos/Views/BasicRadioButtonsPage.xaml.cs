namespace RadioButtonDemos
{
    public partial class BasicRadioButtonsPage : ContentPage
    {
        public BasicRadioButtonsPage()
        {
            InitializeComponent();
        }

        void OnAnimalRadioButtonCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            // CheckedChanged fires for the button that's unchecked too, so only report the checked one.
            if (!e.Value)
                return;

            RadioButton button = sender as RadioButton;
            animalLabel.Text = $"You have chosen: {button.Content}";
        }

        void OnAnimalImageRadioButtonCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (!e.Value)
                return;

            RadioButton button = sender as RadioButton;
            animalImageLabel.Text = $"You have chosen: {button.Value}";
        }
    }
}
