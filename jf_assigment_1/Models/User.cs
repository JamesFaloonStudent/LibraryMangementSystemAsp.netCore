using System.ComponentModel.DataAnnotations;

namespace jf_assigment_1.Models
{
    public class User
    {
        public int UserId { get; set; }

        
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        [Required(ErrorMessage = "User Email is Required")]
        public required string Email { get; set; }

        
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "User Password is Required")]
        public required string Password { get; set; }
    }
}
