using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RestaurantWebApplication.Models;

namespace RestaurantWebApplication.Controllers
{
    public class SessionManager
    {
        public static User LoggedInUser { get; set; }
    }
}

