using System.ComponentModel.DataAnnotations;

namespace ElevateWorkForceSolutions.Models
{
    public class UserProfile
    {
        [Key]
        public string UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [StringLength(200)]
        public string Location { get; set; }
    }
}
