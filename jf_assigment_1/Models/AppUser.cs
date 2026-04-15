using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace jf_assigment_1.Models;

public class AppUser : IdentityUser<int>
{
    [NotMapped]
    public int UserId
    {
        get => Id;
        set => Id = value;
    }

    [Required(ErrorMessage = "User First Name is Required")]
    public string? FirstName { get; set; }

    [Required(ErrorMessage = "User Last Name is Required")]
    public string? LastName { get; set; }

    [NotMapped]
    [Required(ErrorMessage = "User Password is Required")]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [NotMapped]
    [Required(ErrorMessage = "Confirm Password is Required")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    public string? ConfirmPassword { get; set; }
}
