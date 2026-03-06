using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

/*
 * Book Fields: Title, Author, ISBN, Genre, TotalCopies, AvailableCopies.
 * 
 */


namespace jf_assigment_1.Models
{
    public class Book
    {

        [Key]
        [Required(ErrorMessage = "ISBN is Required")]
        public required string ISBN { get; set; }


        [Required(ErrorMessage ="Book Title is Required")]
        public required string Title { get; set; }

        [Required(ErrorMessage = "Book Title is Required")]
        public required string Author { get; set; }

        [Required(ErrorMessage = "Book Title is Required")]
        public required string Genre { get; set; }

        


        [Required(ErrorMessage = "Total Copies is Required")]
        public required int TotalCopies { get; set; }

        [Required(ErrorMessage = "Available Copies is Required")]
        public required int AvailableCopies { get; set; }





    }
}
