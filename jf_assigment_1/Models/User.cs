using System.ComponentModel.DataAnnotations;

namespace jf_assigment_1.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "User First Name is Required")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "User Last Name is Required")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "User Email is Required")]
        public required string Email { get; set; }

        
        [Required(ErrorMessage = "User Phone Number is Required")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "User Password is Required")]
        public required string Password { get; set; }
    }
}
