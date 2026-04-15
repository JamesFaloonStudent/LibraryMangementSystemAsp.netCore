using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace jf_assigment_1.Models
{
    public class BorrowRecord
    {

        public int BorrowRecordId { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }
        [Required(ErrorMessage = "User is Required")]
        public required AppUser User { get; set; }

        [Required]
        [ForeignKey("Book")]
        public string ISBN { get; set; }

        [Required(ErrorMessage = "Book is Required")]
        public required Book Book { get; set; }

       
        public DateTime DueDate { get; set; }


        public required DateTime BorrowDate { get; set
            {
                if (value > DateTime.Now)
                {
                    throw new ArgumentException("Borrow date cannot be in the future.");
                }
                field = value;

                DueDate = DateTime.Now;
                DueDate = DueDate.AddDays(7.0);

            }
        }

        

        public DateTime? ReturnDate { get; set; }

        public bool IsOverdue { get; set; } = false;
    }
}
