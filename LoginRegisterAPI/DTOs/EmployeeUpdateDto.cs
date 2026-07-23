using System.ComponentModel.DataAnnotations;

namespace LoginRegisterAPI.DTOs
{
    public class EmployeeUpdateDto
    {
        [Required]
        public string FirstName { get; set; } 

        [Required]
        public string LastName { get; set; } 

        //[Required]
        //[EmailAddress]
        //public string EmailId { get; set; } 

        [Required]
        public string Mobile { get; set; } 

        //public DateTime Dob { get; set; }

        public string Gender { get; set; } 

        public string Address { get; set; } 

    }
}
