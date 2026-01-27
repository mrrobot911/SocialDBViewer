namespace SocialDB.Repositories
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.EntityFrameworkCore;
    using SocialDB.Data;
    using SocialDB.Models;
    using SocialDB.Repositories.Interfaces;

    public class UserRepository : IUserRepository
    {
        private readonly SocialDbContext _context;

        public UserRepository(SocialDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByNameAsync(string userName)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Name.ToLower() == userName.ToLower());
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<List<UserInformation>> GetUsersByIdsAsync(List<int> userIds)
        {
            return await _context.Users
                .Where(u => userIds.Contains(u.UserId))
                .Select(u => new UserInformation
                {
                    UserId = u.UserId,
                    Name = u.Name,
                    Online = u.Online,
                })
                .ToListAsync();
        }
    }
}