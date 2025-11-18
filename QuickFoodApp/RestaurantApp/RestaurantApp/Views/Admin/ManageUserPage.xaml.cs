using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestaurantApp.Models;
using RestaurantApp.Services;
using RestaurantApp.Views.Admin;
using RestaurantApp.Views.Users;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;


namespace RestaurantApp.Views.Admin
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ManageUserPage : ContentPage
    {
        private readonly UserService _userService = new UserService();

        public ManageUserPage()
        {
            InitializeComponent();
            NavigationPage.SetHasBackButton(this, false);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            var users = await _userService.GetAllUsersAsync();
            UsersListView.ItemsSource = users;
        }

        private async void OnAddNewUserClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ManageUserDetailPage(null));
        }

        private async void OnEditUserClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int userId)
            {
                var users = (UsersListView.ItemsSource as System.Collections.IEnumerable)?.Cast<User>();
                var selectedUser = users?.FirstOrDefault(u => u.UserId == userId);
                if (selectedUser != null)
                {
                    await Navigation.PushAsync(new ManageUserDetailPage(selectedUser));
                }
            }
        }

        private async void OnDeleteUserClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int userId)
            {
                bool confirm = await DisplayAlert("Confirm", "Are you sure you want to delete this user?", "Yes", "No");
                if (confirm)
                {
                    bool isDeleted = await _userService.DeleteUserAsync(userId);
                    if (isDeleted)
                    {
                        await DisplayAlert("Success", "User deleted successfully.", "OK");
                        await LoadUsersAsync();
                    }
                    else
                    {
                        await DisplayAlert("Error", "Failed to delete user.", "OK");
                    }
                }
            }
        }

        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AdminDashboardPage());
        }



    }
}
