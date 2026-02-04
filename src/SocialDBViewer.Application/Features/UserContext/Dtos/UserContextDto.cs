namespace SocialDBViewer.Application.Features.UserContext.Dtos;

using SocialDBViewer.Domain.Entities;

public record UserContextDto(
    User? User,
    List<UserInfoDto> Friends,
    List<UserInfoDto> OnlineFriends,
    List<UserInfoDto> Subscribers,
    List<UserInfoDto> FriendshipOffers,
    List<NewsDto> News);
