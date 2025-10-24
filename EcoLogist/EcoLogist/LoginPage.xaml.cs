using EcoLogist.Models;
using EcoLogist.Services;
using EcoLogist.Views;
using System.Linq;
using Xamarin.Forms;

namespace EcoLogist.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void OnLoginClicked(object sender, System.EventArgs e)
        {
            var username = usernameEntry.Text;
            var password = passwordEntry.Text;
            var selectedRole = rolePicker.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedRole))
            {
                DisplayAlert("Ошибка", "Выберите роль", "OK");
                return;
            }

            var user = DataService.Users.FirstOrDefault(u =>
                u.Username == username && u.Password == password && u.Role == selectedRole);

            if (user != null)
            {
                Application.Current.Properties["CurrentUser"] = user.Username;

                if (user.Role == "Оператор")
                {
                    Application.Current.MainPage = new NavigationPage(new OperatorMainPage());
                }
                else
                {
                    Application.Current.MainPage = new NavigationPage(new DriverMainPage());
                }
            }
            else
            {
                DisplayAlert("Ошибка", "Неверные данные", "OK");
            }
        }
    }
}