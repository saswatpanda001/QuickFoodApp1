using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using RestaurantApp.Models;
using RestaurantApp.Services;
using System.Threading.Tasks;

namespace RestaurantApp.Views.Admin
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ManageUserDetailPage : ContentPage
    {
        private readonly UserService _userService = new UserService();
        private User _currentUser;

        // Constructor to initialize the user data
        public ManageUserDetailPage(User user = null)
        {
            InitializeComponent();
            _currentUser = user ?? new User(); // Handle null user for new user creation

            // Populate fields if user exists
            UsernameEntry.Text = _currentUser.Username;
            EmailEntry.Text = _currentUser.Email;
            PhoneNumberEntry.Text = _currentUser.PhoneNumber;
            PasswordEntry.Text = _currentUser.Password;
            RolePicker.SelectedItem = string.IsNullOrEmpty(_currentUser.Role) ? "User" : _currentUser.Role;
            NavigationPage.SetHasBackButton(this, false);

        }

        // Save Button Click Event
        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameEntry.Text) ||
                string.IsNullOrWhiteSpace(EmailEntry.Text) ||
                string.IsNullOrWhiteSpace(PasswordEntry.Text) ||
                RolePicker.SelectedItem == null)
            {
                await DisplayAlert("Error", "Please fill all the required fields.", "OK");
                return;
            }

            // Update user details from form
            _currentUser.Username = UsernameEntry.Text;
            _currentUser.Email = EmailEntry.Text;
            _currentUser.PhoneNumber = PhoneNumberEntry.Text;
            _currentUser.Password = PasswordEntry.Text;
            _currentUser.Role = RolePicker.SelectedItem.ToString();
            _currentUser.CreatedAt = DateTime.Now;

            bool success;

            if (_currentUser.UserId == 0)
            {
                // Create new user
                success = await _userService.CreateUserAsync(_currentUser);
            }
            else
            {
                // Update existing user
                success = await _userService.UpdateUserAsync(_currentUser);
            }

            await DisplayAlert(success ? "Success" : "Error", success ? "User saved successfully." : "Failed to save user.", "OK");
            await Navigation.PushAsync(new ManageUserPage());
        }

        // Home Button Click Event
        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AdminDashboardPage());
        }
    }
}
