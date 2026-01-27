namespace SocialDB.Repositories.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using SocialDB.Models;

    public interface IUserRepository
    {
        Task<User?> GetUserByNameAsync(string userName);

        Task<List<User>> GetAllUsersAsync();

        Task<User?> GetUserByIdAsync(int userId);

        Task<List<UserInformation>> GetUsersByIdsAsync(List<int> userIds);
    }
}