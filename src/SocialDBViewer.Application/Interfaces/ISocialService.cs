namespace SocialDBViewer.Application.Interfaces;

using SocialDBViewer.Application.Dtos;

public interface ISocialService
{
    Task<UserContextDto?> GetUserContextAsync(string userName);
}
