using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public class User
{
    public int Id { get; set; }
    
    [MaxLength(50)]
    public string Login { get; set; } = string.Empty;
    
    [MaxLength(20)]
    public string Role { get; set; } = string.Empty;
    
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;
}