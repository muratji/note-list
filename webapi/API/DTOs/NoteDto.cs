using System.ComponentModel.DataAnnotations;
namespace API.DTOs;

public class CreateNoteDto
{
    [Required]
    [StringLength(255)]
    public string Title { get; set; } = string.Empty;
    
    public string? Description { get; set; }
}

public class UpdateNoteDto
{
    [StringLength(255)]
    public string? Title { get; set; }
    
    public string? Description { get; set; }
    
    public bool? Completed { get; set; }
}

public class NoteDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Completed { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
