namespace SocialDBViewer.Application.Dtos;

public class UserInfoDto
{
    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool Online { get; set; }
}
