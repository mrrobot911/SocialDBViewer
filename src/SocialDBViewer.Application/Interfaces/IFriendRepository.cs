namespace SocialDBViewer.Application.Interfaces;

using SocialDBViewer.Domain.Entities;

public interface IFriendRepository
{
    Task<List<int>> GetFriendIdsAsync(int userId, CancellationToken ct = default);

    Task<List<Friend>> GetFriendshipOffersAsync(int userId, DateTime sinceDate, CancellationToken ct = default);

    Task<List<Friend>> GetSubscriberRequestsAsync(int userId, CancellationToken ct = default);
}
