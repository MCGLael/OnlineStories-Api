using System.ComponentModel.DataAnnotations;
namespace OnlineStories.API.DTOs
{
    public class StoryCreateDto
    {
        [Required(ErrorMessage = "Title can't be empty")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Summary can't be empty")]
        [MaxLength(600)]
        public string Summary { get; set; } = string.Empty;

        [Required(ErrorMessage = "Content can't be empty")]
        public string Content { get; set; } = string.Empty;
    }
    public class StoryUpdateDto
    {
        [Required(ErrorMessage = "Title can't be empty")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Summary can't be empty")]
        [MaxLength(600)]
        public string Summary { get; set; } = string.Empty;

        [Required(ErrorMessage = "Content can't be empty")]
        public string Content { get; set; } = string.Empty;
    }

    public class StorySummaryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;

        public int FavoriteCount { get; set; }
    }
    public class StoryResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;

        public int FavoriteCount { get; set; }
    }
}
