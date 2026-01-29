namespace SocialDBViewer.Domain.Entities;

public sealed class Message
{
    public int MessageId { get; set; }

    public int AuthorId { get; set; }

    public string Text { get; set; } = string.Empty;

    public DateTime SendDate { get; set; }

    public List<int> Likes { get; set; } = new();
}
