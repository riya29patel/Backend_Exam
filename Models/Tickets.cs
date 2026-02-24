using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    public class Tickets
    {
        [Key]
        public int id { get; set; }

        [Required]
        [MaxLength(255, ErrorMessage = "Maximum Characters 255")]
        public string title { get; set; }

        [Required]
        public string description { get; set; }

        [Required]
        public string status { get; set; }

        [Required]
        public string priority { get; set; }

        [Required]
        public int created_by { get; set; }
        public int assigned_to { get; set; }
        public DateTime created_at { get; set; }
    }

    public class TicketsDTO
    {
        [Key]
        public int id { get; set; }

        [Required]
        public string title { get; set; }

        [Required]
        public string description { get; set; }

        [Required]
        public string status { get; set; }

        [Required]
        public string priority { get; set; }

        [Required]
        public int created_by { get; set; }
        public int assigned_to { get; set; }
        public DateTime created_at { get; set; }
    }

}
