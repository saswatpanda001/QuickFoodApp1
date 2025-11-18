using System;
using System.Collections.Generic;

#nullable disable

namespace RestaurantWebApplication.Models
{
    public partial class Food
    {
        public Food()
        {
            Orders = new HashSet<Order>();
        }

        public int FoodId { get; set; }
        public string FoodName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool Available { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
    }
}
