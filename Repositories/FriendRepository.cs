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

    public class FriendRepository : IFriendRepository
    {
        private readonly SocialDbContext _context;

        public FriendRepository(SocialDbContext context)
        {
            _context = context;
        }

        public async Task<List<int>> GetFriendIdsAsync(int userId)
        {
            var friendIds = await _context.Friends
                .Where(f => (f.FromUserId == userId || f.ToUserId == userId) && f.Status == 2)
                .Select(f => f.FromUserId == userId ? f.ToUserId : f.FromUserId)
                .Distinct()
                .ToListAsync();

            return friendIds;
        }

        public async Task<List<Friend>> GetFriendshipsAsync(int userId)
        {
            return await _context.Friends
                .Where(f => (f.FromUserId == userId || f.ToUserId == userId))
                .ToListAsync();
        }

        public async Task<List<Friend>> GetFriendshipOffersAsync(int userId, DateTime sinceDate)
        {
            return await _context.Friends
                .Where(f => f.ToUserId == userId && f.Status == 0 && f.SendDate > sinceDate)
                .ToListAsync();
        }

        public async Task<List<Friend>> GetSubscriberRequestsAsync(int userId)
        {
            return await _context.Friends
                .Where(f => f.ToUserId == userId && (f.Status == 0 || f.Status == 1))
                .ToListAsync();
        }
    }
}