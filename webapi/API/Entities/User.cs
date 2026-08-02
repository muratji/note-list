using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.Entities;

[Table("User")]
public class User
{
    public int Id { get; set; }
        
    [Required]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;
        
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;
        
    [Required]
    [StringLength(30)]
    public string PasswordHash { get; init; } = string.Empty;
        
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
        
    // Navigation property
    public ICollection<Note> Notes { get; set; } = new List<Note>();
}