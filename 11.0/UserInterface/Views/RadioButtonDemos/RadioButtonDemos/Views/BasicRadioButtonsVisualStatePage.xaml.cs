namespace RadioButtonDemos
{
    public partial class BasicRadioButtonsVisualStatePage : ContentPage
    {
        public BasicRadioButtonsVisualStatePage()
        {
            InitializeComponent();
        }

        void OnRadioButtonCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            // CheckedChanged also fires for the RadioButton that's unchecked.
            if (!e.Value)
                return;

            RadioButton button = sender as RadioButton;
            resultLabel.Text = $"You have chosen: {button.Content}";
        }
    }
}
