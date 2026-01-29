namespace SocialDBViewer.Application.Services;

using SocialDBViewer.Application.Dtos;
using SocialDBViewer.Application.Interfaces;
using SocialDBViewer.Domain.Entities;

public class SocialService : ISocialService
{
    private readonly IUserRepository _userRepository;
    private readonly IFriendRepository _friendRepository;
    private readonly IMessageRepository _messageRepository;

    public SocialService(
        IUserRepository userRepository,
        IFriendRepository friendRepository,
        IMessageRepository messageRepository)
    {
        _userRepository = userRepository;
        _friendRepository = friendRepository;
        _messageRepository = messageRepository;
    }

    public async Task<UserContextDto> GetUserContextAsync(string userName)
    {
        var ctx = new UserContextDto();

        var user = await _userRepository.GetUserByNameAsync(userName);
        if (user is null)
        {
            return ctx;
        }

        ctx.User = user;

        var friendIds = await _friendRepository.GetFriendIdsAsync(user.UserId);
        var friends = await _userRepository.GetUsersByIdsAsync(friendIds);

        ctx.Friends = friends;
        ctx.OnlineFriends = friends.Where(f => f.Online).ToList();

        var subs = await _friendRepository.GetSubscriberRequestsAsync(user.UserId);
        var subIds = subs.Select(s => s.FromUserId).Distinct().ToList();
        ctx.Subscribers = await _userRepository.GetUsersByIdsAsync(subIds);

        var offers = await _friendRepository.GetFriendshipOffersAsync(user.UserId, user.LastVisit);
        var offerIds = offers.Select(o => o.FromUserId).Distinct().ToList();
        ctx.FriendshipOffers = await _userRepository.GetUsersByIdsAsync(offerIds);

        var messages = await _messageRepository.GetMessagesByAuthorIdsAsync(friendIds, user.LastVisit);
        var names = friends.ToDictionary(f => f.UserId, f => f.Name);

        ctx.News = messages.Select(m => new NewsDto
        {
            AuthorId = m.AuthorId,
            AuthorName = names.TryGetValue(m.AuthorId, out var name) ? name : "Unknown",
            Text = m.Text,
            Likes = m.Likes,
        }).ToList();

        return ctx;
    }
}
