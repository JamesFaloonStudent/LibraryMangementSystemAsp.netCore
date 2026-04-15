using System.ComponentModel.DataAnnotations;

namespace jf_assigment_1.Models;

public class Loan
{
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    public int EquipmentId { get; set; }

    public DateTime CheckoutDate { get; set; }

    public DateTime ReturnDate { get; set; }

    public DateTime ExpectedReturnDate { get; set; }
}
