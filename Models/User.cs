using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    public class User
    {
        [Key]
        public int id { get; set; }

        [Required]
        public string name { get; set; }

        [Required]
        public string email { get; set; }

        [Required]
        public string password { get; set; }

        [Required]
        public int role_id  { get; set; }

        [Required]
        public DateTime created_at { get; set; }

    }
    public class UserDTO
    {
        [Key]
        public int id { get; set; }

        [Required]
        public string name { get; set; }

        [Required]
        public string email { get; set; }

        [Required]
        public int role_id { get; set; }

        [Required]
        public DateTime created_at { get; set; }

    }
}
