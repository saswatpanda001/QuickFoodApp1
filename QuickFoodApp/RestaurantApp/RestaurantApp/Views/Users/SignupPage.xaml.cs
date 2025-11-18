using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using RestaurantApp.Models;
using RestaurantApp.Services;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace RestaurantApp.Views.Users
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SignupPage : ContentPage
    {
        private readonly UserService _userService = new UserService();

        public SignupPage()
        {
            InitializeComponent();
            NavigationPage.SetHasBackButton(this, false);
        }

        private async void OnHomeClicked(object sender, EventArgs e)
        {
           
            await Navigation.PushAsync(new AboutPage());
        }


        // ✅ Sign Up Button Clicked
        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            var username = UsernameEntry?.Text?.Trim();
            var email = EmailEntry?.Text?.Trim();
            var phone = PhoneEntry?.Text?.Trim();
            var password = PasswordEntry?.Text;
            var confirmPassword = ConfirmPasswordEntry?.Text;

            // 🔎 Basic Validations
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                await DisplayAlert("Error", "Please fill in all fields.", "OK");
                return;
            }

            // 🔎 Validate Email Format
            if (!IsValidEmail(email))
            {
                await DisplayAlert("Error", "Invalid email format.", "OK");
                return;
            }

            // 🔎 Validate Phone Number
            if (!IsValidPhone(phone))
            {
                await DisplayAlert("Error", "Invalid phone number. Please enter a valid 10-digit phone number.", "OK");
                return;
            }

            // 🔎 Validate Password
            if (password.Length < 6)
            {
                await DisplayAlert("Error", "Password must be at least 6 characters long.", "OK");
                return;
            }

            // 🔎 Confirm Password Match
            if (password != confirmPassword)
            {
                await DisplayAlert("Error", "Passwords do not match.", "OK");
                return;
            }

            // 🔎 Check Email Uniqueness
            var existingUsers = await _userService.GetAllUsersAsync();
            if (existingUsers.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                await DisplayAlert("Error", "Email already exists. Please use another email.", "OK");
                return;
            }

            // 📦 Create User Object
            var newUser = new User
            {
                Username = username,
                Email = email,
                PhoneNumber = phone,
                Password = password,
                Role = "User"
            };

            // 🚀 Call API to Create User
            bool isCreated = await _userService.CreateUserAsync(newUser);
            if (isCreated)
            {
                await DisplayAlert("Success", "Account Created Successfully!", "OK");
                await Navigation.PushAsync(new UserLoginPage());
            }
            else
            {
                await DisplayAlert("Error", "Failed to create account. Please try again.", "OK");
            }
        }

        // ✅ Login Navigation
        private async void OnLoginTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new UserLoginPage());
        }

        // ✅ Email Validation
        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // ✅ Phone Number Validation (10-digit number)
        private bool IsValidPhone(string phone)
        {
            return Regex.IsMatch(phone, @"^\d{10}$");
        }



    }
}
