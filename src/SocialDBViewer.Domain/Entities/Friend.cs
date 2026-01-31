namespace SocialDBViewer.Domain.Entities;

using SocialDBViewer.Domain.Enums;

public sealed class Friend
{
    public int FromUserId { get; set; }

    public int ToUserId { get; set; }

    public FriendshipStatus Status { get; set; }

    public DateTime SendDate { get; set; }
}
