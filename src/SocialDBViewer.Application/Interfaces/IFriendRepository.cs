namespace SocialDBViewer.Application.Interfaces;

using SocialDBViewer.Domain.Entities;

public interface IFriendRepository
{
    Task<List<int>> GetFriendIdsAsync(int userId);

    Task<List<Friend>> GetFriendshipOffersAsync(int userId, DateTime sinceDate);

    Task<List<Friend>> GetSubscriberRequestsAsync(int userId);
}
