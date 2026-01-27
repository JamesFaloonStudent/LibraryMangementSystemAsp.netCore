using System.ComponentModel.DataAnnotations;

namespace jf_assigment_1.Models
{
    public class User
    {

        [Required (ErrorMessage = "User First Name is Required")]
        public required string FirstName { get; set; }

        [Required(ErrorMessage = "User Last Name is Required")]
        public required string LastName { get; set; }

        [Required(ErrorMessage = "User Email is Required")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "User Phone Number is Required")]
        public required string PhoneNumber { get; set; }

        [Required(ErrorMessage = "User Password is Required")]
        public required string Password { get; set; }
    }
}
