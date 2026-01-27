namespace SocialDB.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using SocialDB.Models;
    using SocialDB.Repositories.Interfaces;
    using SocialDB.Services.Interfaces;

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

        public async Task<UserContext> GetUserContextAsync(string userName)
        {
            var userContext = new UserContext();

            var user = await _userRepository.GetUserByNameAsync(userName);
            if (user == null || user.UserId == 0)
            {
                return userContext;
            }

            userContext.User = user;

            // Get friends
            var friendIds = await _friendRepository.GetFriendIdsAsync(user.UserId);
            var friends = await _userRepository.GetUsersByIdsAsync(friendIds);
            userContext.Friends = friends;

            // Get online friends
            userContext.OnlineFriends = friends?.Where(f => f.Online).ToList() ?? new List<UserInformation>();

            // Get subscribers
            var subscriberRequests = await _friendRepository.GetSubscriberRequestsAsync(user.UserId);
            var subscriberIds = subscriberRequests.Select(sr => sr.FromUserId).Distinct().ToList();
            userContext.Subscribers = await _userRepository.GetUsersByIdsAsync(subscriberIds);

            // Get friendship offers
            var friendshipOffers = await _friendRepository.GetFriendshipOffersAsync(user.UserId, user.LastVisit);
            var offerIds = friendshipOffers.Select(fo => fo.FromUserId).Distinct().ToList();
            userContext.FriendshipOffers = await _userRepository.GetUsersByIdsAsync(offerIds);

            // Get news (messages from friends since last visit)
            var messages = await _messageRepository.GetMessagesByAuthorIdsAsync(friendIds, user.LastVisit);
            var userDict = friendIds.Count > 0 ? (await _userRepository.GetUsersByIdsAsync(friendIds))
                .ToDictionary(u => u.UserId, u => u.Name) : new Dictionary<int, string>();

            userContext.News = messages.Select(m => new News
            {
                AuthorId = m.AuthorId,
                AuthorName = userDict[m.AuthorId],
                Text = m.Text,
                Likes = m.Likes,
            }).ToList();

            return userContext;
        }
    }
}