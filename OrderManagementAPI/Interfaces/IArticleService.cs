using OrderManagementAPI.Models;

namespace OrderManagementAPI.Interfaces
{
    public interface IArticleService
    {
        IEnumerable<Article> GetAllArticles();
        Article? GetArticleById(long Id);
        Article CreateArticle(Article article);
        Article? UpdateArticle(long Id, Article article);
        bool DeleteArticle(long Id);
    }
}
