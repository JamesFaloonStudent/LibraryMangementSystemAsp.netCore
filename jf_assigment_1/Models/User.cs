using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
        public string? Email { get; set; }

        
        [Required(ErrorMessage = "User Phone Number is Required")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "User Password is Required")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }


        [NotMapped]
        [Required(ErrorMessage = "Confirm Password is Required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string? ConfirmPassword { get; set; }

    }
}
