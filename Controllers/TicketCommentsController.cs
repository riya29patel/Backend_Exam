using Backend.Models;
using Backend.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TicketCommentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public TicketCommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public IEnumerable<TicketComment> Get()
        {
            return new List<TicketComment>
            {
                new TicketComment {ticket_id = 1, user_id = 1, comment = "ticketComment1",created_at=  new DateTime(2025, 12, 25)}
            };
        }

        [HttpPost("{id}")]
        public async Task<ActionResult<TicketComment>> PostComment(TicketComment comment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _context.TicketComments.Add(comment);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = comment.id }, comment);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTicketComment(int id)
        {
            if (id == 0)
            {
                return BadRequest("Ivalid ID");
            }
            var ticketCommentDelete = _context.TicketComments.Find(id);
            if (ticketCommentDelete == null)
            {
                return NotFound("Ticket not found");
            }
            _context.TicketComments.Remove(ticketCommentDelete);
            _context.SaveChanges();
            return Ok("Ticket Comment Deleted Successfully!");
        }
    }
}
