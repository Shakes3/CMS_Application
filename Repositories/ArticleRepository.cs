using NewsCmsMvc.Models;

namespace NewsCmsMvc.Repositories;

public class ArticleRepository : IArticleRepository
{
    private readonly List<Article> _articles = new()
    {
        new()
        {
            Title = "City Council Approves New Green Transit Plan",
            Content = "The city council approved a multi-year transit package focused on cleaner buses, redesigned feeder routes, and expanded rider information systems. Officials expect the first changes to begin later this year while infrastructure upgrades continue through the next budget cycle.",
            AuthorName = "Staff Writer",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            UpdatedAtUtc = DateTime.UtcNow.AddHours(-6)
        },
        new()
        {
            Title = "Local Startup Tests AI Workflow Tools for Small Newsrooms",
            Content = "Several regional publishers are participating in a newsroom productivity trial aimed at repetitive publishing tasks. Editors said the early focus is on faster internal workflows rather than fully automated reporting.",
            AuthorName = "Staff Writer",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
            UpdatedAtUtc = DateTime.UtcNow.AddHours(-2)
        }
    };

    public IReadOnlyCollection<Article> GetAll() => _articles
        .OrderByDescending(article => article.UpdatedAtUtc)
        .ToList();

    public IReadOnlyCollection<Article> GetByUserName(string userName) => _articles
        .Where(article => article.AuthorName.Equals(userName, StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(article => article.UpdatedAtUtc)
        .ToList();

    public Article? GetByTitle(string title) =>
        _articles.FirstOrDefault(article => article.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

    public void Add(Article article)
    {
        article.CreatedAtUtc = DateTime.UtcNow;
        article.UpdatedAtUtc = DateTime.UtcNow;
        _articles.Add(article);
    }

    public void Update(string originalTitle, Article article)
    {
        var existing = GetByTitle(originalTitle);
        if (existing is null)
        {
            return;
        }

        existing.Title = article.Title;
        existing.Content = article.Content;
        existing.AuthorName = article.AuthorName;
        existing.UpdatedAtUtc = DateTime.UtcNow;
    }
}
