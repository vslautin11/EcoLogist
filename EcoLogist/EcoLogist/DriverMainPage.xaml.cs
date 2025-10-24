using EcoLogist.Services;
using EcoLogist.Views;
using System.Linq;
using Xamarin.Forms;

namespace EcoLogist.Views
{
    public partial class DriverMainPage : TabbedPage
    {
        public DriverMainPage()
        {
            InitializeComponent();
            LoadTasks();
            LoadStatistics();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadTasks();
            LoadStatistics();
        }

        private void LoadTasks()
        {
            tasksListView.ItemsSource = DataService.Tasks.ToList();
        }

        private void LoadStatistics()
        {
            var tasks = DataService.Tasks;
            completedTasksLabel.Text = tasks.Count(t => t.Status == "Завершено").ToString();
            inProgressLabel.Text = tasks.Count(t => t.Status == "В работе").ToString();
        }

        private async void OnTaskSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is Models.Task selectedTask)
            {
                await Navigation.PushAsync(new DriverTaskDetailPage(selectedTask));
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