using API.Entities;

namespace API.Reporsitories;

public interface INoteRepository
{
    Task<List<Note>> GetByUserId(int userId);
    Task<Note?> GetByIdAsync(int id);
}