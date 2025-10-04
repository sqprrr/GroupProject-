using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class Post
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = null!;   // инициализация

        [Required]
        [MinLength(50)]
        public string Content { get; set; } = null!; // инициализация

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public string Author { get; set; } = null!;  // инициализация

        public List<PostTags> PostTags { get; set; } = new List<PostTags>(); // инициализация
    }
}
