using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RestaurantApp.Models;

namespace RestaurantApp.Services
{
    public class FoodService
    {
        private readonly HttpClient _client;
        private readonly string baseUrl = "http://10.0.2.2:22279/api/Food"; // Adjust as needed

        public FoodService()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            };
            _client = new HttpClient(handler);
        }

        // ✅ Get all foods
        public async Task<List<Food>> GetAllFoodsAsync()
        {
            try
            {
                var response = await _client.GetStringAsync(baseUrl);
                return JsonConvert.DeserializeObject<List<Food>>(response) ?? new List<Food>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching foods: {ex.Message}");
                return new List<Food>();
            }
        }

        // ✅ Get food by Id
        public async Task<Food> GetFoodByIdAsync(int foodId)
        {
            try
            {
                var response = await _client.GetAsync($"{baseUrl}/{foodId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<Food>(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching food by Id: {ex.Message}");
            }
            return null;
        }

        // ✅ Create new food
        public async Task<bool> CreateFoodAsync(Food food)
        {
            try
            {
                var json = JsonConvert.SerializeObject(food);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _client.PostAsync(baseUrl, content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating food: {ex.Message}");
                return false;
            }
        }

        // ✅ Update food
        public async Task<bool> UpdateFoodAsync(Food food)
        {
            try
            {
                var json = JsonConvert.SerializeObject(food);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _client.PutAsync($"{baseUrl}/{food.FoodId}", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating food: {ex.Message}");
                return false;
            }
        }

        // ✅ Delete food
        public async Task<bool> DeleteFoodAsync(int foodId)
        {
            try
            {
                var response = await _client.DeleteAsync($"{baseUrl}/{foodId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting food: {ex.Message}");
                return false;
            }
        }
    }
}
