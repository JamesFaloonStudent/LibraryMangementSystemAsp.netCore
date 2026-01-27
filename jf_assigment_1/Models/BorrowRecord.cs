using System.ComponentModel.DataAnnotations;
using System.Data;

namespace jf_assigment_1.Models
{
    public class BorrowRecord
    {
        [Required(ErrorMessage = "User ID is Required")]
        public required User User { get; set; }

        [Required(ErrorMessage = "Book ID is Required")]
        public required Book Book { get; set; }

        [Required(ErrorMessage = "Borrow Date is Required")]
        public required DateTime BorrowDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public bool IsOverdue { get; set; } = false;
    }
}
