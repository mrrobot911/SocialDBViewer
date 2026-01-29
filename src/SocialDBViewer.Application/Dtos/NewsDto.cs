namespace SocialDBViewer.Application.Dtos;

public class NewsDto
{
    public int AuthorId { get; set; }

    public string AuthorName { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public List<int> Likes { get; set; } = new();
}
