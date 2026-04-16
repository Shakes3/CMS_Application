using Microsoft.Data.SqlClient;
using NewsCmsMvc.Models;

namespace NewsCmsMvc.Repositories;

public class SqlArticleRepository : IArticleRepository
{
    private readonly string _connectionString;

    public SqlArticleRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
    }

    public IReadOnlyCollection<Article> GetAll()
    {
        const string sql = """
            SELECT ArticleHeader, ArticleBody, CreationDate, LastModified, UserLastUpdated
            FROM dbo.ArticleDetails
            ORDER BY LastModified DESC, CreationDate DESC;
            """;

        return ReadArticles(sql);
    }

    public IReadOnlyCollection<Article> GetByUserName(string userName)
    {
        const string sql = """
            SELECT ArticleHeader, ArticleBody, CreationDate, LastModified, UserLastUpdated
            FROM dbo.ArticleDetails
            WHERE UserLastUpdated = @UserName
            ORDER BY LastModified DESC, CreationDate DESC;
            """;

        return ReadArticles(sql, ("@UserName", userName));
    }

    public Article? GetByTitle(string title)
    {
        const string sql = """
            SELECT TOP 1 ArticleHeader, ArticleBody, CreationDate, LastModified, UserLastUpdated
            FROM dbo.ArticleDetails
            WHERE ArticleHeader = @ArticleHeader;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@ArticleHeader", title);
        connection.Open();

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapArticle(reader) : null;
    }

    public void Add(Article article)
    {
        const string sql = """
            INSERT INTO dbo.ArticleDetails (ArticleHeader, ArticleBody, CreationDate, LastModified, UserLastUpdated)
            VALUES (@ArticleHeader, @ArticleBody, @CreationDate, @LastModified, @UserLastUpdated);
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@ArticleHeader", article.Title);
        command.Parameters.AddWithValue("@ArticleBody", article.Content);
        command.Parameters.AddWithValue("@CreationDate", article.CreatedAtUtc);
        command.Parameters.AddWithValue("@LastModified", article.UpdatedAtUtc);
        command.Parameters.AddWithValue("@UserLastUpdated", article.AuthorName);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Update(string originalTitle, Article article)
    {
        const string sql = """
            UPDATE dbo.ArticleDetails
            SET ArticleHeader = @ArticleHeader,
                ArticleBody = @ArticleBody,
                LastModified = @LastModified,
                UserLastUpdated = @UserLastUpdated
            WHERE ArticleHeader = @OriginalArticleHeader;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@ArticleHeader", article.Title);
        command.Parameters.AddWithValue("@ArticleBody", article.Content);
        command.Parameters.AddWithValue("@LastModified", article.UpdatedAtUtc);
        command.Parameters.AddWithValue("@UserLastUpdated", article.AuthorName);
        command.Parameters.AddWithValue("@OriginalArticleHeader", originalTitle);
        connection.Open();
        command.ExecuteNonQuery();
    }

    private IReadOnlyCollection<Article> ReadArticles(string sql, params (string Name, object Value)[] parameters)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        foreach (var (name, value) in parameters)
        {
            command.Parameters.AddWithValue(name, value);
        }

        connection.Open();
        using var reader = command.ExecuteReader();
        var articles = new List<Article>();
        while (reader.Read())
        {
            articles.Add(MapArticle(reader));
        }

        return articles;
    }

    private static Article MapArticle(SqlDataReader reader)
    {
        return new Article
        {
            Title = reader["ArticleHeader"]?.ToString() ?? string.Empty,
            Content = reader["ArticleBody"]?.ToString() ?? string.Empty,
            CreatedAtUtc = reader["CreationDate"] is DateTime created ? created : DateTime.UtcNow,
            UpdatedAtUtc = reader["LastModified"] is DateTime modified ? modified : DateTime.UtcNow,
            AuthorName = reader["UserLastUpdated"]?.ToString() ?? string.Empty
        };
    }
}
