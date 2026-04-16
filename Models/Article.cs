using System.ComponentModel.DataAnnotations;

namespace NewsCmsMvc.Models;

public class Article
{
    [Required]
    [StringLength(140)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    [Required]
    [StringLength(60)]
    public string AuthorName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
