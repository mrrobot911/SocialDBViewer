namespace SocialDBViewer.Application.Features.UserContext.Dtos;

public record UserInfoDto(
    int UserId,
    string Name,
    bool Online);
