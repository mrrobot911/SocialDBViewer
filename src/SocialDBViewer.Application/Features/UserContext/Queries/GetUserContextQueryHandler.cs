namespace SocialDBViewer.Application.Features.UserContext.Queries;

using SocialDBViewer.Application.Common.Abstractions;
using SocialDBViewer.Application.Features.UserContext.Dtos;
using SocialDBViewer.Application.Interfaces;
using SocialDBViewer.Domain.Entities;

public class GetUserContextQueryHandler : IRequestHandler<GetUserContextQuery, UserContextDto?>
{
    private readonly IUserRepository _userRepository;
    private readonly IFriendRepository _friendRepository;
    private readonly IMessageRepository _messageRepository;

    public GetUserContextQueryHandler(
        IUserRepository userRepository,
        IFriendRepository friendRepository,
        IMessageRepository messageRepository)
    {
        _userRepository = userRepository;
        _friendRepository = friendRepository;
        _messageRepository = messageRepository;
    }

    public async Task<UserContextDto?> Handle(GetUserContextQuery request, CancellationToken ct = default)
    {
        var user = await _userRepository.GetUserByNameAsync(request.UserName);
        if (user is null)
        {
            return null;
        }

        var friendIds = await _friendRepository.GetFriendIdsAsync(user.UserId);
        var friends = await _userRepository.GetUsersByIdsAsync(friendIds);

        var onlineFriends = friends.Where(f => f.Online).ToList();

        var subs = await _friendRepository.GetSubscriberRequestsAsync(user.UserId);
        var subIds = subs.Select(s => s.FromUserId).Distinct().ToList();
        var subscribers = await _userRepository.GetUsersByIdsAsync(subIds);

        var offers = await _friendRepository.GetFriendshipOffersAsync(user.UserId, user.LastVisit);
        var offerIds = offers.Select(o => o.FromUserId).Distinct().ToList();
        var friendshipOffers = await _userRepository.GetUsersByIdsAsync(offerIds);

        var messages = await _messageRepository.GetMessagesByAuthorIdsAsync(friendIds, user.LastVisit);
        var names = friends.ToDictionary(f => f.UserId, f => f.Name);

        var news = messages.Select(m => new NewsDto(
            m.AuthorId,
            names.TryGetValue(m.AuthorId, out var name) ? name : "Unknown",
            m.Text,
            m.Likes)).ToList();

        return new UserContextDto(
            user,
            friends,
            onlineFriends,
            subscribers,
            friendshipOffers,
            news);
    }
}
