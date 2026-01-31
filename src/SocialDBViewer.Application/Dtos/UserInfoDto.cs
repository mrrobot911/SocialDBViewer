namespace SocialDBViewer.Application.Dtos;

public record UserInfoDto(
    int UserId,
    string Name,
    bool Online);
