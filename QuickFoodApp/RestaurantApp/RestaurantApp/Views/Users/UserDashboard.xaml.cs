using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestaurantApp.Models;
using RestaurantApp.Services;
using RestaurantApp.Views.Users;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace RestaurantApp.Views.Users
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class UserDashboard : ContentPage
    {
        private readonly UserService _userService = new UserService();
        private readonly OrderService _orderService = new OrderService();

        public UserDashboard()
        {
            InitializeComponent();

            // Set greeting message based on the logged-in user
            if (SessionManager.LoggedInUser != null)
                UserGreetingLabel.Text = $"Hi {SessionManager.LoggedInUser.Username}";
            else
                UserGreetingLabel.Text = "Hi Guest";

            NavigationPage.SetHasBackButton(this, false);
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            SessionManager.LoggedInUser = null;
            await Navigation.PushAsync(new UserLoginPage());
        }
        private async void GoToProfile(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ProfilePage());
        }

        private async void GoToOrders(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MyOrdersPage());
        }

        private async void GoToMenu(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new FoodListPage());
        }
    }
}