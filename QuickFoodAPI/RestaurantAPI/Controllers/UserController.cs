using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantAPI.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly RestaurantDbContext _context;

        public UserController(RestaurantDbContext context)
        {
            _context = context;
        }

        // GET: api/User
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }

        // GET: api/User/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            return user;
        }

        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            // 1. Username validation
            if (string.IsNullOrWhiteSpace(user.Username) || user.Username.Length < 4)
                return BadRequest("Username must be at least 4 characters long.");

            // 2. Password validation
            if (string.IsNullOrWhiteSpace(user.Password) || user.Password.Length < 4)
                return BadRequest("Password must be at least 4 characters long.");

            // 3. Email validation
            if (string.IsNullOrWhiteSpace(user.Email))
                return BadRequest("Email is required.");

            // 4. Check unique Username
            if (await _context.Users.AnyAsync(u => u.Username == user.Username))
                return BadRequest("Username already exists.");

            // 5. Check unique Phone Number (only if phone is given)
            if (!string.IsNullOrEmpty(user.PhoneNumber))
            {
                if (await _context.Users.AnyAsync(u => u.PhoneNumber == user.PhoneNumber))
                    return BadRequest("Phone number already exists.");
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.UserId }, user);
        }




        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(int id, User user)
        {
            if (id != user.UserId)
                return BadRequest("User ID mismatch.");

            // 1. Username validation
            if (string.IsNullOrWhiteSpace(user.Username) || user.Username.Length < 4)
                return BadRequest("Username must be at least 4 characters.");

            // 2. Password validation
            if (string.IsNullOrWhiteSpace(user.Password) || user.Password.Length < 4)
                return BadRequest("Password must be at least 4 characters.");

            // 3. Email check
            if (string.IsNullOrWhiteSpace(user.Email))
                return BadRequest("Email is required.");

            // 4. Unique username check (excluding current user)
            if (await _context.Users.AnyAsync(u => u.Username == user.Username && u.UserId != id))
                return BadRequest("Username already exists.");

            // 5. Unique phone number check (excluding current user)
            if (!string.IsNullOrEmpty(user.PhoneNumber))
            {
                if (await _context.Users.AnyAsync(u => u.PhoneNumber == user.PhoneNumber && u.UserId != id))
                    return BadRequest("Phone number already exists.");
            }

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }




        // DELETE: api/User/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }
    }
}