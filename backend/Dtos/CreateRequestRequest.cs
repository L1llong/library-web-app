using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class CreateRequestRequest
{
    [Required]
    [StringLength(80, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;
}