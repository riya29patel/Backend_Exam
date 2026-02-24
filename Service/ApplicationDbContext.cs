using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Service
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        {
            
        }

        public DbSet<Roles> Roles { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<Tickets> Tickets { get; set; }
        public DbSet<TicketStatusLog> TicketStatusLogs { get; set; }
        public DbSet<TicketComment> TicketComments { get; set; }
    }
}
