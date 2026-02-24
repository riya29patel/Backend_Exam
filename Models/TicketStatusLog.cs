using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    public class TicketStatusLog
    {
        [Key]
        public int id { get; set; }
        public int ticket_id { get; set; }
        public string old_status { get; set; }
        public string new_status { get; set; }
        public int changed_by { get; set; }
        public DateTime changed_at { get; set; }
    }
}
