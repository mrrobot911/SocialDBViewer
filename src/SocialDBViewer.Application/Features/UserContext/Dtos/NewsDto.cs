namespace SocialDBViewer.Application.Features.UserContext.Dtos;

public record NewsDto(
    int AuthorId,
    string AuthorName,
    string Text,
    List<int> Likes);
