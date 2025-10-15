using System.ComponentModel.DataAnnotations;

public class MedicineCreateDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = null!;

    [Required, Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Required, DataType(DataType.Date)]
    public DateTime ExpiryDate { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public byte[] ImageData { get; set; }

    [Required]
    public int CategoryId { get; set; }
}
