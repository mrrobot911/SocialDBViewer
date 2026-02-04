namespace SocialDBViewer.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using SocialDBViewer.Application.Features.UserContext.Dtos;
using SocialDBViewer.Application.Interfaces;
using SocialDBViewer.Domain.Entities;
using SocialDBViewer.Domain.ValueObjects;
using SocialDBViewer.Infrastructure.Data;

public class UserRepository : IUserRepository
{
    private readonly SocialDbContext _context;

    public UserRepository(SocialDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetUserByNameAsync(string userName)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Name == new FullName(userName));
    }

    public async Task<User?> GetUserByIdAsync(int userId)
    {
        return await _context.Users.FindAsync(userId);
    }

    public async Task<List<UserInfoDto>> GetUsersByIdsAsync(List<int> userIds)
    {
        if (userIds.Count == 0)
        {
            return new List<UserInfoDto>();
        }

        return await _context.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.UserId))
            .Select(u => new UserInfoDto(
                u.UserId,
                u.Name.Full,
                u.Online))
            .ToListAsync();
    }
}
