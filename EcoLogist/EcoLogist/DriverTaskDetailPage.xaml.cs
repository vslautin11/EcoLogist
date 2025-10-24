using EcoLogist.Models;
using EcoLogist.Services;
using Xamarin.Forms;

namespace EcoLogist.Views
{
    public partial class DriverTaskDetailPage : ContentPage
    {
        private Task _task;

        public DriverTaskDetailPage(Task task)
        {
            InitializeComponent();
            _task = task;
            BindingContext = _task;
            fillSlider.Value = _task.FillPercentage;
            fillPercentageLabel.Text = $"{_task.FillPercentage}%";

            UpdateButtonVisibility();
        }

        private void UpdateButtonVisibility()
        {
            startButton.IsVisible = _task.Status == "Ожидает";
            completeButton.IsVisible = _task.Status == "В работе";
        }

        private void OnStartClicked(object sender, System.EventArgs e)
        {
            _task.Status = "В работе";
            DataService.UpdateTask(_task);
            UpdateButtonVisibility();
            DisplayAlert("Успех", "Задание начато", "OK");
        }

        private void OnCompleteClicked(object sender, System.EventArgs e)
        {
            _task.Status = "Завершено";
            _task.FillPercentage = (int)fillSlider.Value;
            _task.Incident = incidentPicker.SelectedItem?.ToString();
            _task.CompletedDate = System.DateTime.Now;

            DataService.UpdateTask(_task);
            DisplayAlert("Успех", "Задание завершено", "OK");
            Navigation.PopAsync();
        }
    }
}