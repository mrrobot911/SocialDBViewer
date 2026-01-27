namespace SocialDB.Models
{
    public sealed class UserInformation
    {
        public string Name { get; set; } = string.Empty;

        public bool Online { get; set; }

        public int UserId { get; set; }
    }
}
