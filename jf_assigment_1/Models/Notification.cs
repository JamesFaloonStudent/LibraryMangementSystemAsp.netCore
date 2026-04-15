using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace jf_assigment_1.Models;

public class Notification
{
    [Key]
    public int NotificationId { get; set; }

    [ForeignKey("Equipment")]
    public int EquipmentId { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; }



    public DateTime CreatedAt { get; set; }

    public DateTime DueDate { get; set; }
}
