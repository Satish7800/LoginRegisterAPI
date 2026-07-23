using System.ComponentModel.DataAnnotations;

namespace LoginRegisterAPI.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string EmailId { get; set; }

        [Required]
        [Phone]
        public string Mobile { get; set; }

        public DateTime Dob { get; set; }

        public string Gender { get; set; } 

        public string Address { get; set; }
    }
}
