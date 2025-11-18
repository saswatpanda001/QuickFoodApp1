using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RestaurantApp.Models;
using RestaurantApp.Services;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;


namespace RestaurantApp.Views.Users
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class FoodListPage : ContentPage
    {
        private readonly FoodService _foodService = new FoodService();
        private readonly OrderService _orderService = new OrderService();


        public FoodListPage()
        {
            InitializeComponent();
            LoadFoodItems();
            NavigationPage.SetHasBackButton(this, false);
        }

        // Load Food Items
        private async void LoadFoodItems()
        {
            try
            {
                List<Food> foods = await _foodService.GetAllFoodsAsync();
                FoodListView.ItemsSource = foods;

            
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load food items: {ex.Message}", "OK");
            }
        }

        // Navigate to Home Page
        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new UserDashboard());
        }

        // Navigate to Food Details Page
        // Handle Food Selection and Confirm Order
        private async void OnFoodSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
            {
                var selectedFood = (Food)e.SelectedItem;

                bool confirm = await DisplayAlert("Confirm Order",
                    $"Do you want to order {selectedFood.FoodName} for ₹ {selectedFood.Price:F2}?",
                    "Yes", "No");

                if (confirm)
                {
                    var order = new Order
                    {
                        UserId = SessionManager.LoggedInUser.UserId,
                        FoodId = selectedFood.FoodId,
                        Quantity = 1,
                        TotalPrice = selectedFood.Price,
                        OrderDate = DateTime.Now,
                        OrderStatus = "Pending"
                    };

                    bool isOrderPlaced = await _orderService.CreateOrderAsync(order);

                    if (isOrderPlaced)
                    {
                        await DisplayAlert("Success", "Your order has been placed!", "OK");
                        await Navigation.PushAsync(new MyOrdersPage());

                    }
                    else
                    {
                        await DisplayAlert("Error", "Failed to place your order. Please try again.", "OK");
                    }
                }

                FoodListView.SelectedItem = null; // Deselect item after action
            }
        }
    }
}
