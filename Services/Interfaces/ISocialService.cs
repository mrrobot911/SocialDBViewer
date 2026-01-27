namespace SocialDB.Services.Interfaces
{
    using System.Threading.Tasks;
    using SocialDB.Models;

    public interface ISocialService
    {
        Task<UserContext> GetUserContextAsync(string userName);
    }
}