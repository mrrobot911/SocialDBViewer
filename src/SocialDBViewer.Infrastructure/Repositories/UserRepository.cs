namespace SocialDBViewer.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using SocialDBViewer.Application.Features.UserContext.Dtos;
using SocialDBViewer.Application.Interfaces;
using SocialDBViewer.Domain.Common;
using SocialDBViewer.Domain.Entities;
using SocialDBViewer.Domain.Exceptions;
using SocialDBViewer.Domain.ValueObjects;
using SocialDBViewer.Infrastructure.Data;

public class UserRepository : IUserRepository
{
    private readonly SocialDbContext _context;

    public UserRepository(SocialDbContext context)
    {
        _context = context;
    }

    public async Task<Result<User>> GetUserByNameAsync(string userName, CancellationToken ct = default)
    {
        var nameResult = FullName.Create(userName);

        if (nameResult.IsFailure)
        {
            return Result<User>.Failure(nameResult.Error);
        }

        var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Name == nameResult.Value);

        if (user is null)
        {
            return Result<User>.Failure(UserErrors.NotFound(userName));
        }

        return Result<User>.Success(user);
    }

    public async Task<User?> GetUserByIdAsync(int userId, CancellationToken ct = default)
    {
        return await _context.Users.FindAsync(userId);
    }

    public async Task<List<UserInfoDto>> GetUsersByIdsAsync(List<int> userIds, CancellationToken ct = default)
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
