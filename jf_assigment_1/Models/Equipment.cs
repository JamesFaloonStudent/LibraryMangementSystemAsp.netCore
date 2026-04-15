using System.ComponentModel.DataAnnotations;

namespace jf_assigment_1.Models;

public class Equipment
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string AssetTag { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string DeviceName { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;
}
