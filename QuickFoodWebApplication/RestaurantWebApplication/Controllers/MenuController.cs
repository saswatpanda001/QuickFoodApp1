using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RestaurantWebApplication.Models;
using RestaurantWebApplication.Controllers;
using Microsoft.EntityFrameworkCore;



namespace RestaurantWebApplication.Controllers
{
    public class MenuController : Controller
    {
        private readonly AppDbContext _context;

        public MenuController(AppDbContext context)
        {
            _context = context;
        }

        // Display all food items
        public async Task<IActionResult> Index()
        {
            var foods = await _context.Foods.ToListAsync();
            return View(foods);
        }

        // Display food details
        public async Task<IActionResult> Details(int id)
        {
            var food = await _context.Foods.FirstOrDefaultAsync(f => f.FoodId == id);
            if (food == null)
            {
                return NotFound();
            }
            return View(food);
        }

        [HttpPost]
        public async Task<IActionResult> BookOrder(int foodId, int quantity)
        {
            if (SessionManager.LoggedInUser == null)
            {
                return RedirectToAction("Login", "Accounts");
            }

            var food = await _context.Foods.FirstOrDefaultAsync(f => f.FoodId == foodId);
            if (food == null || !food.Available)
            {
                return NotFound();
            }

            var order = new Order
            {
                UserId = SessionManager.LoggedInUser.UserId,
                FoodId = food.FoodId,
                Quantity = quantity,
                TotalPrice = food.Price * quantity,
                OrderStatus = "Ordered",
                OrderDate = DateTime.Now
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your order has been placed successfully!";
            return RedirectToAction("Index");
        }

        // Display all orders
        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                                .Include(o => o.Food)
                                .Include(o => o.User)
                                .Where(o => o.UserId == SessionManager.LoggedInUser.UserId)
                                .OrderByDescending(o => o.OrderDate)
                                .ToListAsync();

            return View(orders);
        }

        // Delete order by ID
        [HttpPost]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Order deleted successfully!";
            return RedirectToAction("Orders");
        }


    }
}
