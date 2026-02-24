using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    public class Roles
    {
        [Key]
        public int id { get; set; }

        [Required]
        public string name { get; set; }
    }
}
