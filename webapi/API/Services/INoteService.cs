using API.DTOs;
using API.Entities;

namespace API.Services;

public interface INoteService
{
    Task<List<Note>> GetNotesAsync(int userId);
    Task<NoteDto> CreateNoteAsync(NoteDto noteDto);
}