namespace SocialDBViewer.Application.Interfaces;

using SocialDBViewer.Application.Features.UserContext.Dtos;
using SocialDBViewer.Domain.Common;
using SocialDBViewer.Domain.Entities;

public interface IUserRepository
{
    Task<Result<User>> GetUserByNameAsync(string userName, CancellationToken ct = default);

    Task<User?> GetUserByIdAsync(int userId, CancellationToken ct = default);

    Task<List<UserInfoDto>> GetUsersByIdsAsync(List<int> userIds, CancellationToken ct = default);
}
