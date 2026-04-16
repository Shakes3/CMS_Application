using System.ComponentModel.DataAnnotations;

namespace NewsCmsMvc.Models;

public class UserAccount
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
    public string PasswordHash { get; set; } = string.Empty;

    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Writer;

    public string Status { get; set; } = "Pending";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginUtc { get; set; }
}
