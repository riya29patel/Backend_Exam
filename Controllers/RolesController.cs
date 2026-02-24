using Backend.Models;
using Backend.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public IEnumerable<Roles> Get()
        {
            return new List<Roles>
            {
                new Roles {name="Manager"},
                new Roles {name="User"}
            };
        }

        [HttpPost("{id}")]
        public async Task<ActionResult<Roles>> PostRole(Roles role)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return CreatedAtAction(nameof(Get), new { id = role.id }, role);
        }
    }
}
