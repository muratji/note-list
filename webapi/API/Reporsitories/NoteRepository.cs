using API.Data;
using API.Entities;

namespace API.Reporsitories;

public class NoteRepository : INoteRepository
{
    private readonly ApplicationDbContext _context;
    
    public NoteRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<Note?> GetByIdAsync(int id)
    {
        return await _context.Notes.FindAsync(id);
    }
    
}