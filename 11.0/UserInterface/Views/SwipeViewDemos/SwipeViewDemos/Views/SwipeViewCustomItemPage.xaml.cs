using System.Windows.Input;

namespace SwipeViewDemos
{
    public partial class SwipeViewCustomItemPage : ContentPage
    {
        public ICommand CheckAnswerCommand { get; private set; }

        public SwipeViewCustomItemPage()
        {
            InitializeComponent();
            CheckAnswerCommand = new Command<string>(CheckAnswer);
            BindingContext = this;
        }

        async void OnIncorrectAnswerInvoked(object sender, EventArgs e)
        {
            await DisplayAlertAsync("Incorrect!", "Try again.", "OK");
        }

        async void OnCorrectAnswerInvoked(object sender, EventArgs e)
        {
            await DisplayAlertAsync("Correct!", "The answer is 2.", "OK");
        }

        async void CheckAnswer(string result)
        {
            if (string.IsNullOrWhiteSpace(result))
                return;

            swipeView2.Close();

            if (int.TryParse(result, out int number) && number == 4)
                await DisplayAlertAsync("Correct!", "The answer is 4.", "OK");
            else
                await DisplayAlertAsync("Incorrect!", "Try again.", "OK");
        }
    }
}
