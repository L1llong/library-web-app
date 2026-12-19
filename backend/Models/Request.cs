using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public class Request
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
    
    public int BookId { get; set; }
    public int StatusId { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Навигационные свойства для EF Core
    public Book? Book { get; set; }
    public Status? Status { get; set; }
    public User? CreatedByUser { get; set; }
    public User? AssigneeUser { get; set; }
}