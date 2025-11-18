using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RestaurantWebApplication.Models;
using RestaurantWebApplication.Controllers;
using Microsoft.EntityFrameworkCore;
namespace RestaurantWebApplication.Models
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Login Page
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                SessionManager.LoggedInUser = user;

                if (user.Role == "Admin")
                    return RedirectToAction("AdminDashboard", "Account");
                else
                    return RedirectToAction("Dashboard", "Account");
            }

            ViewBag.ErrorMessage = "Invalid credentials. Please try again.";
            return View();
        }

        // GET: Signup Page
        public IActionResult Signup()
        {
            return View();
        }

        // POST: Signup
        [HttpPost]
        public async Task<IActionResult> Signup(User user, string confirmPassword)
        {
            if (_context.Users.Any(u => u.Email == user.Email))
            {
                ViewBag.ErrorMessage = "Email is already registered.";
                return View();
            }

            if (user.Password != confirmPassword)
            {
                ViewBag.ErrorMessage = "Passwords do not match.";
                return View();
            }

            user.CreatedAt = DateTime.Now;
            user.Role = "User";

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        // GET: Reset Password Page
        public IActionResult ResetPassword()
        {
            return View();
        }

        // POST: Reset Password
        [HttpPost]
        public async Task<IActionResult> ResetPassword(string email, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ViewBag.ErrorMessage = "Passwords do not match.";
                return View();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                ViewBag.ErrorMessage = "No account found with this email.";
                return View();
            }

            user.Password = password;
            await _context.SaveChangesAsync();

            ViewBag.SuccessMessage = "Password has been reset successfully.";
            return RedirectToAction("Login");
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
