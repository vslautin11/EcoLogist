using EcoLogist.Models;
using Xamarin.Forms;

namespace EcoLogist.Views
{
    public partial class TaskDetailPage : ContentPage
    {
        public TaskDetailPage(Task task)
        {
            InitializeComponent();
            BindingContext = task;
        }

        private void OnContactDriverClicked(object sender, System.EventArgs e)
        {
            DisplayAlert("Информация", "Функция связи с водителем в разработке", "OK");
        }
    }
}