namespace LoginRegisterAPI.DTOs
{
    public class EmployeeResponseDto
    {
        public int Id { get; set; }

        public string FirstName { get; set; } 
        public string LastName { get; set; }

        public string EmailId { get; set; }
        public string Mobile { get; set; } 

        public DateTime Dob { get; set; }

        public string Gender { get; set; } 

        public string Address { get; set; } 
    }
}
