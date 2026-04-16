using System.ComponentModel.DataAnnotations;

namespace NewsCmsMvc.Models.ViewModels;

public class RegisterViewModel
{
    [Required]
    [StringLength(60)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = string.Empty;
}
