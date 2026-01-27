using System.ComponentModel.DataAnnotations;
using System.Data;

namespace jf_assigment_1.Models
{
    public class BorrowRecord
    {
        [Required(ErrorMessage = "User ID is Required")]
        public required User user { get; set; }

        [Required(ErrorMessage = "Book ID is Required")]
        public required Book book { get; set; }

        [Required(ErrorMessage = "Borrow Date is Required")]
        public required DateTime BorrowDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public bool IsOverdue { get; set; } = false;
    }
}
