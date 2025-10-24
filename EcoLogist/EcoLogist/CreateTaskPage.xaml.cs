using EcoLogist.Models;
using EcoLogist.Services;
using System;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration.iOSSpecific;

namespace EcoLogist.Views
{
    public partial class CreateTaskPage : ContentPage
    {
        public CreateTaskPage()
        {
            InitializeComponent();
            datePicker.Date = DateTime.Now;
            timePicker.Time = DateTime.Now.TimeOfDay;
        }

        private void OnCreateClicked(object sender, System.EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(addressEntry.Text) || driverPicker.SelectedItem == null)
            {
                DisplayAlert("Ошибка", "Заполните все обязательные поля", "OK");
                return;
            }

            var task = new Task
            {
                Address = addressEntry.Text,
                Driver = driverPicker.SelectedItem.ToString(),
                Date = datePicker.Date + timePicker.Time,
                Notes = notesEditor.Text,
                Status = "Ожидает"
            };

            DataService.CreateTask(task);
            DisplayAlert("Успех", "Задание создано", "OK");
            Navigation.PopAsync();
        }
    }
}