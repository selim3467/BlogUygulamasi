namespace BlogUygulama.Models.Entities
{
    public class UserFollow:BaseEntity
    {
        public int Id { get; set; }

        // Takip eden kişi
        public int FollowerId { get; set; }
        public User Follower { get; set; }

        // Takip edilen kişi
        public int FollowingId { get; set; }
        public User Following { get; set; }

        public DateTime FollowDate { get; set; } = DateTime.Now;
    }
}
