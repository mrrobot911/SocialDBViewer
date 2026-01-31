namespace SocialDBViewer.Application.Dtos;

public record NewsDto(
    int AuthorId,
    string AuthorName,
    string Text,
    List<int> Likes);
