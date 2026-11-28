using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class StatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}