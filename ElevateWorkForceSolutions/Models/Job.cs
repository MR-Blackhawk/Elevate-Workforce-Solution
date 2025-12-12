using System.ComponentModel.DataAnnotations;

namespace ElevateWorkForceSolutions.Models
{
    public class Job
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The Title field is required.")]
        public string Title { get; set; }

        public string Company { get; set; }

        [Required(ErrorMessage = "The Location field is required.")]
        public string Location { get; set; }

        public decimal Salary { get; set; }

        [Required(ErrorMessage = "The Description field is required.")]
        public string Description { get; set; }

        public DateTime PostedDate { get; set; } = DateTime.Now;

        public string UserName { get; set; }
    }
}
