namespace SocialDB.Repositories.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using SocialDB.Models;

    public interface IFriendRepository
    {
        Task<List<int>> GetFriendIdsAsync(int userId);

        Task<List<Friend>> GetFriendshipsAsync(int userId);

        Task<List<Friend>> GetFriendshipOffersAsync(int userId, DateTime sinceDate);

        Task<List<Friend>> GetSubscriberRequestsAsync(int userId);
    }
}