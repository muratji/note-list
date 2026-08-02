using API.Data;
using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Reporsitories;

public class NoteRepository : INoteRepository
{
    private readonly ApplicationDbContext _context;
    
    public NoteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Note>> GetByUserId(int userId)
    {
        return await _context.Notes.Where(n => n.UserId == userId)
            .ToListAsync();
    }
    
    public async Task<Note?> GetByIdAsync(int id)
    {
        return await _context.Notes.FindAsync(id);
    }
    
}