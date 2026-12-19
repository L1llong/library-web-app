using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public class Status
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Request> Requests { get; set; } = new List<Request>();
}
