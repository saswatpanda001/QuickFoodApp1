using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantApp.Models
{
    public class Food
    {
        public int FoodId { get; set; }
        public string FoodName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool Available { get; set; } = true;
    }
}
