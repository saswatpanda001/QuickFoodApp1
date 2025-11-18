using RestaurantApp.Models;
using RestaurantApp.Services;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;


namespace RestaurantApp.Views.Admin
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AdminDashboardPage : ContentPage
    {
        private readonly UserService _userService = new UserService();
        private readonly FoodService _foodService = new FoodService();
        private readonly OrderService _orderService = new OrderService();

        public AdminDashboardPage()
        {
            InitializeComponent();
            LoadDashboardData();
            NavigationPage.SetHasBackButton(this, false);
        }

        private async void LoadDashboardData()
        {
            try
            {
                // API calls to get data
                var users = await _userService.GetAllUsersAsync();
                var orders = await _orderService.GetAllOrdersAsync();
                var foods = await _foodService.GetAllFoodsAsync();

                // Binding data to UI
                BindingContext = new
                {
                    WelcomeMessage = $"Welcome, {SessionManager.LoggedInUser.Username}!",
                    UserCount = users?.Count ?? 0,
                    OrderCount = orders?.Count ?? 0,
                    FoodCount = foods?.Count ?? 0
                };
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load data: {ex.Message}", "OK");
            }
        }
        

        private async void ManageUsers(object sender, EventArgs e) {
            await Navigation.PushAsync(new ManageUserPage());
        }

        private async void ManageFood(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ManageFoodPage());
        }

        private async void OnGenerateReportClicked(object sender, EventArgs e)
        {
            try
            {
                // 1. Fetch data using your services
                var users = await _userService.GetAllUsersAsync();
                var foods = await _foodService.GetAllFoodsAsync();
                var orders = await _orderService.GetAllOrdersAsync();

                // 2. Build the report using StringBuilder
                var sb = new StringBuilder();
                sb.AppendLine("===== RESTAURANT APP REPORT =====");
                sb.AppendLine($"Generated On: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine($"Total Users: {users?.Count ?? 0}");
                sb.AppendLine($"Total Foods: {foods?.Count ?? 0}");
                sb.AppendLine($"Total Orders: {orders?.Count ?? 0}");
                sb.AppendLine();

                // Users Section
                sb.AppendLine("----- Users -----");
                if (users != null && users.Count > 0)
                {
                    foreach (var user in users)
                    {
                        sb.AppendLine($"ID: {user.UserId}, Name: {user.Username}, Email: {user.Email}, Role: {user.Role}");
                    }
                }
                else
                {
                    sb.AppendLine("No users available.");
                }

                sb.AppendLine();

                // Foods Section
                sb.AppendLine("----- Foods -----");
                if (foods != null && foods.Count > 0)
                {
                    foreach (var food in foods)
                    {
                        sb.AppendLine($"ID: {food.FoodId}, Name: {food.FoodName}, Price: {food.Price:C}, Description: {food.Description}");
                    }
                }
                else
                {
                    sb.AppendLine("No foods available.");
                }

                sb.AppendLine();

                // Orders Section
                sb.AppendLine("----- Orders -----");
                if (orders != null && orders.Count > 0)
                {
                    foreach (var order in orders)
                    {
                        sb.AppendLine($"Order ID: {order.OrderId}, User ID: {order.UserId}, Total Amount: {order.TotalPrice:C}, Status: {order.OrderStatus}, Date: {order.OrderDate:yyyy-MM-dd}");
                    }
                }
                else
                {
                    sb.AppendLine("No orders available.");
                }

                // 3. Save the report locally
                var fileName = $"Restaurant_Report_{DateTime.Now:yyyyMMddHHmmss}.txt";
                var folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                var filePath = Path.Combine(folderPath, fileName);
                File.WriteAllText(filePath, sb.ToString());

                // 4. Provide an option to share the report
                await Share.RequestAsync(new ShareFileRequest
                {
                    Title = "Restaurant Report",
                    File = new ShareFile(filePath)
                });

                // 5. Show confirmation message
                await DisplayAlert("Report Generated", $"Report saved successfully at:\n{filePath}", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Failed to generate report: " + ex.Message, "OK");
            }
        }

        private async void BulkDeleteOrdersClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new BulkOrderDeletion());
        }

        private async void BulkDeleteUsersClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new UserBulkDeletionPage());
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AdminLogin());
        }











    }
}

