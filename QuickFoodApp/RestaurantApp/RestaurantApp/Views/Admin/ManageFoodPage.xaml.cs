using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestaurantApp.Models;
using RestaurantApp.Services;
using RestaurantApp.Views.Users;
using RestaurantApp.Views.Admin ;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace RestaurantApp.Views.Admin
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ManageFoodPage : ContentPage
    {
        private readonly FoodService _foodService = new FoodService();

        public ManageFoodPage()
        {
            InitializeComponent();
            LoadFoods();
            NavigationPage.SetHasBackButton(this, false);
        }

        // Load Food List
        private async void LoadFoods()
        {
            FoodListView.ItemsSource = await _foodService.GetAllFoodsAsync();
        }

        // Add New Food
        private async void OnAddFoodClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ManageFoodDetailPage());
        }

        // Edit Food
        private async void OnEditClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var food = button?.BindingContext as Food;
            if (food != null)
            {
                await Navigation.PushAsync(new ManageFoodDetailPage(food));
            }
        }

        // Delete Food
        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var food = button?.BindingContext as Food;

            if (food != null && await DisplayAlert("Confirm", $"Are you sure you want to delete {food.FoodName}?", "Yes", "No"))
            {
                bool success = await _foodService.DeleteFoodAsync(food.FoodId);
                if (success)
                {
                    await DisplayAlert("Success", "Food deleted successfully.", "OK");
                    LoadFoods();
                }
                else
                {
                    await DisplayAlert("Error", "Failed to delete food.", "OK");
                }
            }
        }

        // Navigate to Home
        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AdminDashboardPage());
        }
    }
}