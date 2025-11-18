using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using RestaurantApp.Views.Users;
using RestaurantApp.Services;
using RestaurantApp.Models;

namespace RestaurantApp.Views.Users
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MyOrdersPage : ContentPage
    {
        private readonly OrderService _orderService = new OrderService();
        private readonly FoodService _foodService = new FoodService();

        public MyOrdersPage()
        {
            InitializeComponent();
            NavigationPage.SetHasBackButton(this, false);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadOrdersAsync();
        }

        // Home Navigation
        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new UserDashboard());
        }

        // Load Orders for Logged-in User
        private async Task LoadOrdersAsync()
        {
            try
            {
                var allOrders = await _orderService.GetAllOrdersAsync();
                int loggedInUserId = SessionManager.LoggedInUser.UserId;

                var userOrders = allOrders.Where(o => o.UserId == loggedInUserId).ToList();
                var allFoods = await _foodService.GetAllFoodsAsync();

                foreach (var order in userOrders)
                {
                    var food = allFoods.FirstOrDefault(f => f.FoodId == order.FoodId);
                    order.FoodId = food.FoodId;
                }

                OrdersListView.ItemsSource = userOrders;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load orders: {ex.Message}", "OK");
            }
        }

        // Delete Order with Confirmation
        private async void OnDeleteOrderClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int orderId)
            {
                bool confirm = await DisplayAlert("Confirm", "Are you sure you want to cancel this order?", "Yes", "No");
                if (confirm)
                {
                    bool isDeleted = await _orderService.DeleteOrderAsync(orderId);
                    if (isDeleted)
                    {
                        await DisplayAlert("Success", "Order canceled successfully.", "OK");
                        await LoadOrdersAsync();
                    }
                    else
                    {
                        await DisplayAlert("Error", "Failed to cancel the order.", "OK");
                    }
                }
            }
        }
    }
}