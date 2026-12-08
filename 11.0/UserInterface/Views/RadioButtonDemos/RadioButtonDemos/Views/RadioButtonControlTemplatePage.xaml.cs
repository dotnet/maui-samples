namespace RadioButtonDemos
{
    public partial class RadioButtonControlTemplatePage : ContentPage
    {
        public RadioButtonControlTemplatePage()
        {
            InitializeComponent();
        }

        void OnAnimalRadioButtonCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            // CheckedChanged also fires for the RadioButton that's unchecked.
            if (!e.Value)
                return;

            RadioButton button = sender as RadioButton;
            animalLabel.Text = $"You have chosen: {button.Value}";
        }
    }
}
