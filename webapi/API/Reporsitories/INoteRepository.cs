using API.Entities;

namespace API.Reporsitories;

public interface INoteRepository
{
    Task<Note?> GetByIdAsync(int id);
}