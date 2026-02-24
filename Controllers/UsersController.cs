using Backend.Models;
using Backend.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IEnumerable<User> Get()
        {
            return new List<User>
            {
                new User {name = "admin", email= "admin@gmail.com", password = "admin123", role_id = 1, created_at=  new DateTime(2025, 12, 25)}
            };
        }

        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _context.User.Add(user);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = user.id }, user);
            
        }

    }
}
