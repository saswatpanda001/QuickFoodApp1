using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RestaurantApp.Models;
using RestaurantApp.Services;
using System.Collections.ObjectModel;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using RestaurantApp.Models;
using RestaurantApp.Services;
using RestaurantApp.Views.Admin;
using RestaurantApp.Views.Users;


namespace RestaurantApp.Views.Admin
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class UserBulkDeletionPage : ContentPage
    {

        private readonly UserService _userService = new UserService();
        public ObservableCollection<User> Users { get; set; }

        public UserBulkDeletionPage()
        {
            InitializeComponent();
            Users = new ObservableCollection<User>();
            BindingContext = this;
            NavigationPage.SetHasBackButton(this, false);
        }

        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AdminDashboardPage());
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadUsers();
        }

        private async Task LoadUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            Users.Clear();
            foreach (var user in users)
            {
                user.IsSelected = false;
                Users.Add(user);
            }
        }

        private void OnSelectAllClicked(object sender, EventArgs e)
        {
            bool allSelected = Users.All(u => u.IsSelected);
            foreach (var user in Users)
            {
                user.IsSelected = !allSelected;
            }
            UsersCollectionView.ItemsSource = null;
            UsersCollectionView.ItemsSource = Users;
        }

        private async void OnDeleteSelected(object sender, EventArgs e)
        {
            var selectedUsers = Users.Where(u => u.IsSelected).ToList();

            if (selectedUsers.Count == 0)
            {
                await DisplayAlert("Error", "No users selected for deletion.", "OK");
                return;
            }

            bool confirm = await DisplayAlert("Confirm", $"Delete {selectedUsers.Count} users?", "Yes", "No");
            if (!confirm) return;

            foreach (var user in selectedUsers.ToList())
            {
                bool deleted = await _userService.DeleteUserAsync(user.UserId);
                if (deleted)
                {
                    Users.Remove(user);
                }
            }

            await DisplayAlert("Success", "Selected users deleted.", "OK");
        }

    }
}