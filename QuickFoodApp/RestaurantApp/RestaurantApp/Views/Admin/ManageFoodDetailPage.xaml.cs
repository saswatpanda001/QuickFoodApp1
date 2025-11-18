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
    public partial class ManageFoodDetailPage : ContentPage
    {
        private readonly FoodService _foodService = new FoodService();
        private Food _currentFood;

        public ManageFoodDetailPage(Food food = null)
        {
            InitializeComponent();
            _currentFood = food ?? new Food();
            LoadFoodData();
            NavigationPage.SetHasBackButton(this, false);
        }

        private void LoadFoodData()
        {
            FoodNameEntry.Text = _currentFood.FoodName;
            DescriptionEditor.Text = _currentFood.Description;
            PriceEntry.Text = _currentFood.Price > 0 ? _currentFood.Price.ToString() : "";
            AvailableSwitch.IsToggled = _currentFood.Available;
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FoodNameEntry.Text) || string.IsNullOrWhiteSpace(PriceEntry.Text))
            {
                await DisplayAlert("Error", "Please fill in all fields.", "OK");
                return;
            }

            _currentFood.FoodName = FoodNameEntry.Text;
            _currentFood.Description = DescriptionEditor.Text;
            _currentFood.Price = decimal.Parse(PriceEntry.Text);
            _currentFood.Available = AvailableSwitch.IsToggled;

            bool success;
            if (_currentFood.FoodId == 0)
            {
                success = await _foodService.CreateFoodAsync(_currentFood);
            }
            else
            {
                success = await _foodService.UpdateFoodAsync(_currentFood);
            }

            if (success)
            {
                await DisplayAlert("Success", "Food saved successfully.", "OK");
                await Navigation.PushAsync(new ManageFoodPage());
            }
            else
            {
                await DisplayAlert("Error", "Failed to save food.", "OK");
            }
        }
        // Home Navigation
        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AdminDashboardPage());
        }
    }
}