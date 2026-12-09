using GameStore.Models;

namespace GameStore.Interfaces
{
    public interface IArticle
    {
        IEnumerable<Article> GetAllArticles();
        IEnumerable<Article> GetPublishedArticles(int count);
        Article GetArticle(int id);
        void AddArticle(Article article);
        void UpdateArticle(Article article);
        void TogglePublish(int id);
        void DeleteArticle(int id);
    }
}
