namespace SocialDBViewer.Application.Dtos;

using SocialDBViewer.Domain.Entities;

public class UserContextDto
{
    public User? User { get; set; }

    public List<UserInfoDto> Friends { get; set; } = new();

    public List<UserInfoDto> OnlineFriends { get; set; } = new();

    public List<UserInfoDto> Subscribers { get; set; } = new();

    public List<UserInfoDto> FriendshipOffers { get; set; } = new();

    public List<NewsDto> News { get; set; } = new();
}
