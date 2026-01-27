namespace SocialDB.Models
{
    using System.Collections.Generic;

    public sealed class News
    {
        public int AuthorId { get; set; }

        public string AuthorName { get; set; } = string.Empty;

        public List<int> Likes { get; set; } = new List<int>();

        public string Text { get; set; } = string.Empty;
    }
}
