namespace SocialDBViewer.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using SocialDBViewer.Application.Dtos;
using SocialDBViewer.Application.Interfaces;
using SocialDBViewer.Domain.Entities;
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
            .FirstOrDefaultAsync(u => u.Name.ToLower() == userName.ToLower());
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
            .Where(u => userIds.Contains(u.UserId))
            .Select(u => new UserInfoDto
            {
                UserId = u.UserId,
                Name = u.Name,
                Online = u.Online,
            })
            .ToListAsync();
    }
}
