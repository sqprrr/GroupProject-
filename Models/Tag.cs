using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class Tag
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;

        public List<PostTags> PostTags { get; set; } = new List<PostTags>();
    }
}
