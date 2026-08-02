using API.Data;
using API.DTOs;
using API.Entities;
using API.Reporsitories;

namespace API.Services;

public class NoteService : INoteService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<UserService> _logger;
    private readonly INoteRepository _noteRepository;
    
    public NoteService(IConfiguration configuration, ILogger<UserService> logger, INoteRepository noteRepository) {
        _configuration = configuration;
        _logger = logger;
        _noteRepository = noteRepository;
    }

    public async Task<List<Note>> GetNotesAsync(int userId)
    {
        return await _noteRepository.GetByUserId(userId);
    }

    Task<NoteDto> CreateNoteAsync(NoteDto noteDto)
    {
        
    }
}