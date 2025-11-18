using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestaurantApp.Models;
using RestaurantApp.Services;
using RestaurantApp.Views.Admin;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using RestaurantApp.Views.Users;

namespace RestaurantApp.Views.Admin
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AdminLogin : ContentPage
    {
        private readonly UserService _userService = new UserService();

        public AdminLogin()
        {
            InitializeComponent();
            NavigationPage.SetHasBackButton(this, false);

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
                u.Email.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password && u.Role == "Admin");

            if (matchingUser != null)
            {
                await DisplayAlert("Login", $"Welcome {matchingUser.Username}!", "OK");
                // Navigate to HomePage or Dashboard
                SessionManager.LoggedInUser = matchingUser;
                await Navigation.PushAsync(new AdminDashboardPage());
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

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AboutPage());
        }



    }
}