namespace OnlineStories.API.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

       public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

        public ICollection<Story> Stories { get; set; } = new List<Story>();
    }
}
