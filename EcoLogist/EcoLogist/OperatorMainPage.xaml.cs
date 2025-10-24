using EcoLogist.Services;
using EcoLogist.Views;
using System.Linq;
using Xamarin.Forms;

namespace EcoLogist.Views
{
    public partial class OperatorMainPage : ContentPage
    {
        public OperatorMainPage()
        {
            InitializeComponent();
            LoadStatistics();
            tasksListView.ItemsSource = DataService.Tasks;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadStatistics();
            tasksListView.ItemsSource = DataService.Tasks.ToList();
        }

        private void LoadStatistics()
        {
            var tasks = DataService.Tasks;
            totalLabel.Text = tasks.Count.ToString();
            inProgressLabel.Text = tasks.Count(t => t.Status == "В работе").ToString();
            completedLabel.Text = tasks.Count(t => t.Status == "Завершено").ToString();
        }

        private async void OnCreateTaskClicked(object sender, System.EventArgs e)
        {
            await Navigation.PushAsync(new CreateTaskPage());
        }

        private async void OnTaskSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is Models.Task selectedTask)
            {
                await Navigation.PushAsync(new TaskDetailPage(selectedTask));
                tasksListView.SelectedItem = null;
            }
        }

        private async void OnLogoutClicked(object sender, System.EventArgs e)
        {
            Application.Current.Properties.Remove("CurrentUser");
            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }
    }
}