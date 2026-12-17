namespace OnlineStories.API.Entities
{
    public class Favorite
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int StoryId { get; set; }
        public Story Story { get; set; } = null!;

        public DateTime DateFavorited { get; set; } = DateTime.UtcNow;
    }
}
