namespace SocialDB.Repositories
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.EntityFrameworkCore;
    using SocialDB.Data;
    using SocialDB.Models;
    using SocialDB.Repositories.Interfaces;

    public class MessageRepository : IMessageRepository
    {
        private readonly SocialDbContext _context;

        public MessageRepository(SocialDbContext context)
        {
            _context = context;
        }

        public async Task<List<Message>> GetMessagesByAuthorIdsAsync(List<int> authorIds, DateTime sinceDate)
        {
            return await _context.Messages
                .Where(m => authorIds.Contains(m.AuthorId) && m.SendDate > sinceDate)
                .ToListAsync();
        }
    }
}