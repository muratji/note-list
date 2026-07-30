using System.ComponentModel.DataAnnotations;

namespace API.Entities;

public class Note
{
    public int NoteId { get; set; }
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
    public bool IsImportant { get; set; }
    // Foreign key
    public int UserId { get; set; }
        
    // Navigation property
    public User User { get; set; } = null!;
}