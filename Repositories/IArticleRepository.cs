using NewsCmsMvc.Models;

namespace NewsCmsMvc.Repositories;

public interface IArticleRepository
{
    IReadOnlyCollection<Article> GetAll();
    IReadOnlyCollection<Article> GetByUserName(string userName);
    Article? GetByTitle(string title);
    void Add(Article article);
    void Update(string originalTitle, Article article);
}
