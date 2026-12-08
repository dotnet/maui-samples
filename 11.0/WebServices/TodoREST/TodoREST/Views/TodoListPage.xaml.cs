using TodoREST.Models;
using TodoREST.Services;

namespace TodoREST.Views
{
    public partial class TodoListPage : ContentPage
    {
        ITodoService _todoService;

        public TodoListPage(ITodoService service)
        {
            InitializeComponent();
            _todoService = service;
        }

        protected async override void OnAppearing()
        {
            base.OnAppearing();
            collectionView.ItemsSource = await _todoService.GetTasksAsync();
        }

        async void OnAddItemClicked(object sender, EventArgs e)
        {
            var navigationParameter = new Dictionary<string, object>
            {
                { nameof(TodoItem), new TodoItem { ID = Guid.NewGuid().ToString() } }
            };
            await Shell.Current.GoToAsync(nameof(TodoItemPage), navigationParameter);
        }

        async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not TodoItem todoItem)
                return;

            // Clear the selection, so the same item can be selected again after coming back.
            collectionView.SelectedItem = null;

            var navigationParameter = new Dictionary<string, object>
            {
                { nameof(TodoItem), todoItem }
            };
            await Shell.Current.GoToAsync(nameof(TodoItemPage), navigationParameter);
        }
    }
}
