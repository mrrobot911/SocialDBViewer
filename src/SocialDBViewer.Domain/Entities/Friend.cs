namespace SocialDBViewer.Domain.Entities;

public sealed class Friend
{
    public int FromUserId { get; set; }

    public int ToUserId { get; set; }

    public int Status { get; set; }

    public DateTime SendDate { get; set; }
}
