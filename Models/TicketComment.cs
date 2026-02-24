using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    public class TicketComment
    {
        [Key]
        public int id { get; set; }

        [ForeignKey("Tickets")]
        public int ticket_id { get; set; }

        [ForeignKey("User")]
        public int user_id { get; set; }

        [Required]
        public string comment { get; set; }

        [Required]
        public DateTime created_at { get; set; }
    }
}
