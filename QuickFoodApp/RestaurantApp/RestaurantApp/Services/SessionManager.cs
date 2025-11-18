using System;
using System.Collections.Generic;
using System.Text;
using RestaurantApp.Models;


namespace RestaurantApp.Services
{
    class SessionManager
    {
        public static RestaurantApp.Models.User LoggedInUser { get; set; }
    }
}

