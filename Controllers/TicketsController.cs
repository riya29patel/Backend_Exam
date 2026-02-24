using Backend.Models;
using Backend.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public TicketsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IEnumerable<Tickets> Get()
        {
            return new List<Tickets>
            {
                new Tickets {title = "ticket1", description= "ticketDesc1", status = "OPEN", priority = "HIGH", created_by=1, assigned_to=1, created_at=  new DateTime(2025, 12, 25)}
            };
        }

        [HttpPost]
        public async Task<ActionResult<Tickets>> PostTicket(Tickets ticket)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _context.Tickets.Add(ticket);
            _context.SaveChanges();

            return CreatedAtAction(nameof(Get), new { id = ticket.id }, ticket);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTicket(int id)
        {
            if(id == 0)
            {
                return BadRequest("Ivalid ID");
            }
            var ticketDelete = _context.Tickets.Find(id);
            if(ticketDelete == null)
            {
                return NotFound("Ticket not found");
            }
            _context.Tickets.Remove(ticketDelete);
            _context.SaveChanges();
            return Ok("Ticket Deleted Successfully!");
        }
    }
}
