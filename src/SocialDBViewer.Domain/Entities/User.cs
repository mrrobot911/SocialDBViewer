namespace SocialDBViewer.Domain.Entities;

public sealed class User
{
    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Gender { get; set; }

    public DateTime DateOfBirth { get; set; }

    public DateTime LastVisit { get; set; }

    public bool Online { get; set; }
}
