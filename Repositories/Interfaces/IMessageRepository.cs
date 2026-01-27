namespace SocialDB.Repositories.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using SocialDB.Models;

    public interface IMessageRepository
    {
        Task<List<Message>> GetMessagesByAuthorIdsAsync(List<int> authorIds, DateTime sinceDate);
    }
}