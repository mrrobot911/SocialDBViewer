namespace SocialDBViewer.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using SocialDBViewer.Application.Interfaces;
using SocialDBViewer.Domain.Entities;
using SocialDBViewer.Infrastructure.Data;

public class MessageRepository : IMessageRepository
{
    private readonly SocialDbContext _context;

    public MessageRepository(SocialDbContext context)
    {
        _context = context;
    }

    public async Task<List<Message>> GetMessagesByAuthorIdsAsync(List<int> authorIds, DateTime sinceDate, CancellationToken ct = default)
    {
        if (authorIds.Count == 0)
        {
            return new List<Message>();
        }

        return await _context.Messages
            .AsNoTracking()
            .Where(m => authorIds.Contains(m.AuthorId) && m.SendDate > sinceDate)
            .OrderByDescending(m => m.SendDate)
            .ToListAsync();
    }
}
