using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestaurantApp.Services;
using RestaurantApp.Models;
using RestaurantApp.Views.Users;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace RestaurantApp.Views.Users
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ProfilePage : ContentPage
    {
        private readonly UserService _userService = new UserService();
        private User currentUser;

        public ProfilePage()
        {
            InitializeComponent();
            LoadProfile();
            NavigationPage.SetHasBackButton(this, false);
        }

        // Load user details
        private async void LoadProfile()
        {
            if (SessionManager.LoggedInUser == null)
            {
                await DisplayAlert("Error", "No user is logged in.", "OK");
                await Navigation.PushAsync(new LoginPage());
                return;
            }

            int userId = SessionManager.LoggedInUser.UserId;
            currentUser = await _userService.GetUserByIdAsync(userId);

            if (currentUser != null)
            {
                NameEntry.Text = currentUser.Username;
                EmailEntry.Text = currentUser.Email;
                PhoneEntry.Text = currentUser.PhoneNumber;
                
            }
            else
            {
                await DisplayAlert("Error", "Failed to load user data.", "OK");
            }
        }

        // Update profile
        private async void OnUpdateClicked(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                await DisplayAlert("Error", "No user data found.", "OK");
                return;
            }

            // Get updated values
            string newName = NameEntry.Text?.Trim();
            string newEmail = EmailEntry.Text?.Trim();
            string newPhone = PhoneEntry.Text?.Trim();
           

            // Validate inputs
            if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newEmail))
            {
                await DisplayAlert("Error", "Name and Email are required.", "OK");
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(newEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                await DisplayAlert("Error", "Invalid email format.", "OK");
                return;
            }

            if (!string.IsNullOrWhiteSpace(newPhone) && !System.Text.RegularExpressions.Regex.IsMatch(newPhone, @"^\d{10}$"))
            {
                await DisplayAlert("Error", "Phone number must be 10 digits.", "OK");
                return;
            }

            // Update user data
            currentUser.Username = newName;
            currentUser.Email = newEmail;
            currentUser.PhoneNumber = newPhone;
        

            bool isUpdated = await _userService.UpdateUserAsync(currentUser);

            if (isUpdated)
            {
                SessionManager.LoggedInUser = await _userService.GetUserByIdAsync(currentUser.UserId);
                await DisplayAlert("Success", "Profile updated successfully.", "OK");
            }
            else
            {
                await DisplayAlert("Error", "Failed to update profile.", "OK");
            }
        }

        // Navigate to Home
        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new UserDashboard());
        }

        // Logout and navigate to LoginPage
        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            SessionManager.LoggedInUser = null;
            await Navigation.PushAsync(new UserLoginPage());
        }
    }
}