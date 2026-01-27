namespace SocialDB.Models
{
    using System;

    public sealed class Friend
    {
        public int FromUserId { get; set; }

        public DateTime SendDate { get; set; }

        public int Status { get; set; }

        public int ToUserId { get; set; }
    }
}
