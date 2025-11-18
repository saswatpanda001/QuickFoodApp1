using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantWebApplication.Models;

namespace RestaurantWebApplication.Controllers
{
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Users
        public async Task<IActionResult> Index()
        {
            return View(await _context.Users.ToListAsync());
        }

        // GET: Users/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Users/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserId,Username,Password,Email,PhoneNumber,CreatedAt,Role")] User user, string confirmPassword)
        {
            // Default Role
            if (string.IsNullOrEmpty(user.Role))
            {
                user.Role = "User";
            }

            // Duplicate checks
            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
                ModelState.AddModelError("Email", "Email is already registered.");

            if (await _context.Users.AnyAsync(u => u.Username == user.Username))
                ModelState.AddModelError("Username", "Username already exists.");

            if (await _context.Users.AnyAsync(u => u.PhoneNumber == user.PhoneNumber))
                ModelState.AddModelError("PhoneNumber", "Phone number already exists.");

            // Username Length
            if (user.Username == null || user.Username.Length < 5)
                ModelState.AddModelError("Username", "Username must be at least 5 characters.");

            // Email length
            if (user.Email == null || user.Email.Length < 6)
                ModelState.AddModelError("Email", "Email must be at least 6 characters.");

            // Role
            if (user.Role != "User" && user.Role != "Admin")
                ModelState.AddModelError("Role", "Role must be User or Admin.");

          

            // Password length
            if (user.Password == null || user.Password.Length < 8)
                ModelState.AddModelError("Password", "Password must be at least 8 characters.");

            // Final validation check
            if (!ModelState.IsValid)
                return View(user);

            // Defaults
            user.CreatedAt = DateTime.Now;

            _context.Add(user);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }



        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // POST: Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UserId,Username,Password,Email,PhoneNumber,CreatedAt,Role")] User user, string confirmPassword)
        {
            if (id != user.UserId)
                return NotFound();

            // Duplicate checks (excluding current user)
            if (await _context.Users.AnyAsync(u => u.Email == user.Email && u.UserId != user.UserId))
                ModelState.AddModelError("Email", "Email is already in use by another user.");

            if (await _context.Users.AnyAsync(u => u.Username == user.Username && u.UserId != user.UserId))
                ModelState.AddModelError("Username", "Username already exists.");

            if (await _context.Users.AnyAsync(u => u.PhoneNumber == user.PhoneNumber && u.UserId != user.UserId))
                ModelState.AddModelError("PhoneNumber", "Phone number already exists.");

            // Username Length
            if (user.Username == null || user.Username.Length < 5)
                ModelState.AddModelError("Username", "Username must be at least 5 characters.");

            // Email Length
            if (user.Email == null || user.Email.Length < 6)
                ModelState.AddModelError("Email", "Email must be at least 6 characters.");

            // Role validation
            if (user.Role != "User" && user.Role != "Admin")
                ModelState.AddModelError("Role", "Role must be User or Admin.");

            // Password length
            if (user.Password == null || user.Password.Length < 8)
                ModelState.AddModelError("Password", "Password must be at least 8 characters.");

            if (!ModelState.IsValid)
                return View(user);

            try
            {
                _context.Update(user);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Users.Any(e => e.UserId == user.UserId))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }


        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }



        // GET: Users/BulkDelete
        public async Task<IActionResult> BulkDelete()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }

        // POST: Users/BulkDelete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkDeleteConfirmed(List<int> selectedUserIds)
        {
            if (selectedUserIds == null || !selectedUserIds.Any())
            {
                TempData["ErrorMessage"] = "No users selected for deletion.";
                return RedirectToAction(nameof(BulkDelete));
            }

            var usersToDelete = await _context.Users.Where(u => selectedUserIds.Contains(u.UserId)).ToListAsync();

            if (usersToDelete.Count == 0)
            {
                TempData["ErrorMessage"] = "Selected users not found.";
                return RedirectToAction(nameof(BulkDelete));
            }

            _context.Users.RemoveRange(usersToDelete);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{usersToDelete.Count} user(s) deleted successfully.";
            return RedirectToAction(nameof(BulkDelete));
        }




    }
}
