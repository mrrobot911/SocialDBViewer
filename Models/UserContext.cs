namespace SocialDB.Models
{
    using System.Collections.Generic;

    public sealed class UserContext
    {
        public User? User { get; set; }

        public List<UserInformation> Friends { get; set; } = new List<UserInformation>();

        public List<UserInformation> OnlineFriends { get; set; } = new List<UserInformation>();

        public List<UserInformation> Subscribers { get; set; } = new List<UserInformation>();

        public List<UserInformation> FriendshipOffers { get; set; } = new List<UserInformation>();

        public List<News> News { get; set; } = new List<News>();
    }
}
