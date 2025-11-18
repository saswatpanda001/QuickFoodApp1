using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RestaurantWebApplication.Models;
using RestaurantWebApplication.Controllers;
using Microsoft.EntityFrameworkCore;

using System.Collections.Generic;

using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;


namespace RestaurantWebApplication.Controllers
{
    public class AccountsController : Controller
    {
        private readonly AppDbContext _context;

        public AccountsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email && u.Password == password && u.Role == "User");
            if (user != null)
            {
                SessionManager.LoggedInUser = user;
                return RedirectToAction("Dashboard", "Accounts");
            }

            ViewBag.ErrorMessage = "Invalid credentials! or role not defined";
            return View();
        }

        // Logout
        public IActionResult Logout()
        {
            SessionManager.LoggedInUser = null;
            return Redirect("/");
            ;
        }

        // GET: Signup
        public IActionResult Signup()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Signup(User user, string confirmPassword)
        {

            if (string.IsNullOrEmpty(user.Role))
            {
                user.Role = "User"; // Set default role if not provided
            }

            // Check if the email already exists
            if (_context.Users.Any(u => u.Email == user.Email))
            {
                ViewBag.ErrorMessage = "Email is already registered.";
                return View();
            }

            // Check if the username already exists
            if (_context.Users.Any(u => u.Username == user.Username))
            {
                ViewBag.ErrorMessage = "Username is already taken. Please choose a different one.";
                return View();
            }

            if (_context.Users.Any(u => u.PhoneNumber == user.PhoneNumber))
            {
                ViewBag.ErrorMessage = "Phone Number is already taken. Please choose a different one.";
                return View();
            }


            // Username Length Validation
            if (user.Username.Length < 5)
            {
                ViewBag.ErrorMessage = "Username must be at least 5 characters.";
                return View();
            }

            // Email Length Validation
            if (user.Email.Length < 6)
            {
                ViewBag.ErrorMessage = "Email must be at least 6 characters.";
                return View();
            }

            

            // Role Validation
            if (user.Role != "Admin" && user.Role != "User")
            {
                ViewBag.ErrorMessage = "Invalid role. Role must be either 'Admin' or 'User'.";
                return View();
            }

            // Check if passwords match
            if (user.Password != confirmPassword)
            {
                ViewBag.ErrorMessage = "Passwords do not match.";
                return View();
            }

            // Password Length Validation
            if (user.Password.Length < 8)
            {
                ViewBag.ErrorMessage = "Password must be at least 8 characters.";
                return View();
            }

            // Set default values for new user
            user.CreatedAt = DateTime.Now;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }





        // GET: Reset Password
        public IActionResult ResetPassword()
        {
            return View();
        }

        // POST: Reset Password
        [HttpPost]
        public async Task<IActionResult> ResetPassword(string email, string password, string confirmPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                ViewBag.ErrorMessage = "No account found with this email.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.ErrorMessage = "Passwords do not match.";
                return View();
            }

            user.Password = password; // Hashing should be done in real-world scenarios
            await _context.SaveChangesAsync();

            ViewBag.SuccessMessage = "Password reset successful!";
            return View();
        }


        public async Task<IActionResult> Dashboard()
        {
            if (SessionManager.LoggedInUser == null || string.IsNullOrEmpty(SessionManager.LoggedInUser.Username))
            {
                return RedirectToAction("Login");
            }

            var totalUsers = await _context.Users.CountAsync();
            var totalOrders = await _context.Orders.CountAsync();

            var latestOrders = await _context.Orders
                                  .Include(o => o.User)
                                  .Where(o => o.User.Email == SessionManager.LoggedInUser.Email)
                                  .OrderByDescending(o => o.OrderDate)
                                  .Take(5)
                                  .ToListAsync();


            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.LatestOrders = latestOrders;
            ViewBag.LoggedinUser = SessionManager.LoggedInUser;
            return View(SessionManager.LoggedInUser);

        }



        // Admin Login Page
        [HttpGet]
        public IActionResult AdminLogin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AdminLogin(string username, string password)
        {
            var adminUser = await _context.Users
                                           .FirstOrDefaultAsync(u => u.Email == username
                                                                 && u.Password == password
                                                                 && u.Role == "Admin");

            if (adminUser != null)
            {
                SessionManager.LoggedInUser = adminUser;
                TempData["SuccessMessage"] = "Admin login successful!";
                return RedirectToAction("AdminDashboard", "Accounts");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid credentials or not an Admin!";
                return View(SessionManager.LoggedInUser);
            }
        }


        public IActionResult GenerateCsv()
        {
            var data = from o in _context.Orders
                       join f in _context.Foods on o.FoodId equals f.FoodId
                       join u in _context.Users on o.UserId equals u.UserId
                       select new
                       {
                           OrderId = o.OrderId,
                           Username = u.Username,
                           FoodName = f.FoodName,
                           Quantity = o.Quantity,
                           TotalPrice = o.TotalPrice,
                           OrderStatus = o.OrderStatus,
                           OrderDate = o.OrderDate
                       };

            var csvBuilder = new StringBuilder();
            csvBuilder.AppendLine("OrderId,Username,FoodName,Quantity,TotalPrice,OrderStatus,OrderDate");

            foreach (var item in data)
            {
                csvBuilder.AppendLine($"{item.OrderId},{item.Username},{item.FoodName},{item.Quantity},{item.TotalPrice.ToString(CultureInfo.InvariantCulture)},{item.OrderStatus},{item.OrderDate}");
            }

            var bytes = Encoding.UTF8.GetBytes(csvBuilder.ToString());
            return File(bytes, "text/csv", "OrdersReport.csv");
        }


        public IActionResult AdminDashboard()
        {
            // Data for Overview
            ViewBag.TotalFoods = _context.Foods.Count();
            ViewBag.TotalOrders = _context.Orders.Count();
            ViewBag.TotalUsers = _context.Users.Count();

            // Recent Orders
            var recentOrders = _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToList();

            return View(recentOrders);
        }

        // GET: User/EditProfile
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            if (SessionManager.LoggedInUser == null)
            {
                return RedirectToAction("Login", "Accounts"); // Redirect if not logged in
            }

            var userId = SessionManager.LoggedInUser.UserId;
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: User/EditProfile
        [HttpPost]
        public async Task<IActionResult> EditProfile(User updatedUser)
        {
            if (SessionManager.LoggedInUser == null)
            {
                return RedirectToAction("Login", "Accounts");
            }

            var userId = SessionManager.LoggedInUser.UserId;
            var existingUser = await _context.Users.FindAsync(userId);

            if (existingUser == null)
            {
                return NotFound();
            }


            if (_context.Users.Any(u => u.Email == updatedUser.Email && u.UserId != userId))
            {
                ViewBag.ErrorMessage = "Email already exists.";
                return View(existingUser);
            }


            if (_context.Users.Any(u => u.Username == updatedUser.Username && u.UserId != userId))
            {
                
                ViewBag.ErrorMessage = "Username already exists.";
                return View(existingUser);
            }

            // Update user details
            existingUser.Username = updatedUser.Username;
            existingUser.Email = updatedUser.Email;
            existingUser.PhoneNumber = updatedUser.PhoneNumber;
            existingUser.Password = updatedUser.Password;

            await _context.SaveChangesAsync();
            ViewBag.SuccessMessage = "Profile updated successfully!";

            return View(existingUser);
        }


























    }
}
