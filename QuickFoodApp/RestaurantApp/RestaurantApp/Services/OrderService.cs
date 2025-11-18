using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RestaurantApp.Models;

namespace RestaurantApp.Services
{
    public class OrderService
    {
        private readonly HttpClient _client;
        private readonly string baseUrl = "http://10.0.2.2:22279/api/Order"; // Adjust as needed

        public OrderService()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            };
            _client = new HttpClient(handler);
        }

        // ✅ Get all orders
        public async Task<List<Order>> GetAllOrdersAsync()
        {
            try
            {
                var response = await _client.GetStringAsync(baseUrl);
                return JsonConvert.DeserializeObject<List<Order>>(response) ?? new List<Order>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching orders: {ex.Message}");
                return new List<Order>();
            }
        }

        // ✅ Get order by Id
        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            try
            {
                var response = await _client.GetAsync($"{baseUrl}/{orderId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<Order>(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching order by Id: {ex.Message}");
            }
            return null;
        }

        // ✅ Create a new order
        public async Task<bool> CreateOrderAsync(Order order)
        {
            try
            {
                var json = JsonConvert.SerializeObject(order);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _client.PostAsync(baseUrl, content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating order: {ex.Message}");
                return false;
            }
        }

        // ✅ Update order
        public async Task<bool> UpdateOrderAsync(Order order)
        {
            try
            {
                var json = JsonConvert.SerializeObject(order);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _client.PutAsync($"{baseUrl}/{order.OrderId}", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating order: {ex.Message}");
                return false;
            }
        }

        // ✅ Delete order
        public async Task<bool> DeleteOrderAsync(int orderId)
        {
            try
            {
                var response = await _client.DeleteAsync($"{baseUrl}/{orderId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting order: {ex.Message}");
                return false;
            }
        }
    }
}
