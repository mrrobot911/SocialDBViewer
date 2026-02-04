namespace SocialDBViewer.Application.Interfaces;

using SocialDBViewer.Application.Features.UserContext.Dtos;
using SocialDBViewer.Domain.Entities;

public interface IUserRepository
{
    Task<User?> GetUserByNameAsync(string userName);

    Task<User?> GetUserByIdAsync(int userId);

    Task<List<UserInfoDto>> GetUsersByIdsAsync(List<int> userIds);
}
