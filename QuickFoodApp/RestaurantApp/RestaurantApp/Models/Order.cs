using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantApp.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public int FoodId { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string OrderStatus { get; set; } = "Pending";
        public bool IsSelected { get; set; } // For CheckBox Selection


        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}
