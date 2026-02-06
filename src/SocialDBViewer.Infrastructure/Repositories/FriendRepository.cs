namespace SocialDBViewer.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using SocialDBViewer.Application.Interfaces;
using SocialDBViewer.Domain.Entities;
using SocialDBViewer.Domain.Enums;
using SocialDBViewer.Infrastructure.Data;

public class FriendRepository : IFriendRepository
{
    private readonly SocialDbContext _context;

    public FriendRepository(SocialDbContext context)
    {
        _context = context;
    }

    public async Task<List<int>> GetFriendIdsAsync(int userId, CancellationToken ct = default)
    {
        return await _context.Friends
            .AsNoTracking()
            .Where(f => (f.FromUserId == userId || f.ToUserId == userId) && f.Status == FriendshipStatus.Accepted)
            .Select(f => f.FromUserId == userId ? f.ToUserId : f.FromUserId)
            .Distinct()
            .ToListAsync();
    }

    public async Task<List<Friend>> GetFriendshipOffersAsync(int userId, DateTime sinceDate, CancellationToken ct = default)
    {
        return await _context.Friends
            .AsNoTracking()
            .Where(f => f.ToUserId == userId && f.Status == FriendshipStatus.Pending && f.SendDate > sinceDate)
            .ToListAsync();
    }

    public async Task<List<Friend>> GetSubscriberRequestsAsync(int userId, CancellationToken ct = default)
    {
        return await _context.Friends
            .AsNoTracking()
            .Where(f => f.ToUserId == userId && (f.Status == FriendshipStatus.Pending || f.Status == FriendshipStatus.Requested))
            .ToListAsync();
    }
}
