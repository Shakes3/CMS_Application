using System.ComponentModel.DataAnnotations;

namespace NewsCmsMvc.Models.ViewModels;

public class ArticleEditorViewModel
{
    public string? OriginalTitle { get; set; }

    [Required]
    [StringLength(140)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;
}
