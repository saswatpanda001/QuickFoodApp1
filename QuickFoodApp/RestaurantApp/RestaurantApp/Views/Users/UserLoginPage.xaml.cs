using System;
using System.Linq;
using System.Threading.Tasks;
using RestaurantApp.Models;
using RestaurantApp.Services;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using RestaurantApp.Models;
using RestaurantApp.Views.Users;
using System.Text;

namespace RestaurantApp.Views.Users
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class UserLoginPage : ContentPage
    {
        private readonly UserService _userService = new UserService();

        public UserLoginPage()
        {
            InitializeComponent();
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            SessionManager.LoggedInUser = null;
            await Navigation.PushAsync(new UserLoginPage());
        }


        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string usernameOrEmail = UsernameEntry.Text?.Trim();
            string password = PasswordEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(usernameOrEmail) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Please enter both username/email and password.", "OK");
                return;
            }

            // Fetch users from API
            var users = await _userService.GetAllUsersAsync();
            var matchingUser = users.FirstOrDefault(u =>
                (u.Email.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase) ||
                 u.Username.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase)) &&
                u.Password == password && u.Role=="User");

            if (matchingUser != null)
            {
                await DisplayAlert("Login", $"Welcome {matchingUser.Username}!", "OK");
                // Navigate to HomePage or Dashboard
                SessionManager.LoggedInUser = matchingUser;
                await Navigation.PushAsync(new UserDashboard());
            }
            else
            {
                await DisplayAlert("Error", "Invalid email or password or incorrect role", "OK");
            }
        }

        private async void OnSignUpTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SignupPage());
        }

        private async void OnForgotPasswordTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ForgotPasswordPage());
        }

        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AboutPage());
        }

    }
}
