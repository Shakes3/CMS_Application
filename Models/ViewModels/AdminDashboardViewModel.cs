namespace NewsCmsMvc.Models.ViewModels;

public class AdminDashboardViewModel
{
    public IReadOnlyCollection<UserAccount> Users { get; set; } = Array.Empty<UserAccount>();
    public IReadOnlyCollection<UserAccount> PendingRegistrationRequests { get; set; } = Array.Empty<UserAccount>();
    public IReadOnlyCollection<Article> RecentArticles { get; set; } = Array.Empty<Article>();
}
