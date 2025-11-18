using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestaurantApp.Models;
using RestaurantApp.Services;
using RestaurantApp.Views.Users;
using RestaurantApp.Views.Admin;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Collections.ObjectModel;




namespace RestaurantApp.Views.Admin
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class BulkOrderDeletion : ContentPage
    {
        public ObservableCollection<Order> Orders { get; set; }
        private readonly OrderService _orderService = new OrderService();

        public BulkOrderDeletion()
        {
            InitializeComponent();
            Orders = new ObservableCollection<Order>();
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
            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            Orders.Clear();
            foreach (var order in orders)
            {
                order.IsSelected = false;
                Orders.Add(order);
            }
            OrdersCollectionView.ItemsSource = Orders;
        }

        private void OnSelectAllClicked(object sender, EventArgs e)
        {
            foreach (var order in Orders)
            {
                order.IsSelected = true;
            }
            OrdersCollectionView.ItemsSource = null; // Refresh the view
            OrdersCollectionView.ItemsSource = Orders;
        }

        private void OnDeselectAllClicked(object sender, EventArgs e)
        {
            foreach (var order in Orders)
            {
                order.IsSelected = false;
            }
            OrdersCollectionView.ItemsSource = null; // Refresh the view
            OrdersCollectionView.ItemsSource = Orders;
        }

        private async void OnDeleteSelectedClicked(object sender, EventArgs e)
        {
            var selectedOrders = Orders.Where(o => o.IsSelected).ToList();
            if (!selectedOrders.Any())
            {
                await DisplayAlert("Error", "No orders selected for deletion.", "OK");
                return;
            }

            bool confirm = await DisplayAlert("Confirm", $"Are you sure you want to delete {selectedOrders.Count} order(s)?", "Yes", "No");
            if (!confirm) return;

            bool allDeleted = true;
            foreach (var order in selectedOrders.ToList())
            {
                bool deleted = await _orderService.DeleteOrderAsync(order.OrderId);
                if (deleted)
                {
                    Orders.Remove(order);
                }
                else
                {
                    allDeleted = false;
                }
            }

            if (allDeleted)
                await DisplayAlert("Success", "Selected orders deleted successfully.", "OK");
            else
                await DisplayAlert("Partial Success", "Some orders could not be deleted.", "OK");
        }
    }
}