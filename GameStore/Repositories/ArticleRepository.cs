using GameStore.Data;
using GameStore.Interfaces;
using GameStore.Models;

namespace GameStore.Repositories
{
    public class ArticleRepository : IArticle
    {
        private ApplicationContext _context;

        public ArticleRepository(ApplicationContext context)
        {
            _context = context;
        }

        public IEnumerable<Article> GetAllArticles()
        {
            return _context.Articles.OrderByDescending(e => e.CreatedAt).ToList();
        }

        public IEnumerable<Article> GetPublishedArticles(int count)
        {
            return _context.Articles
                .Where(e => e.IsPublished)
                .OrderByDescending(e => e.CreatedAt)
                .Take(count)
                .ToList();
        }

        public Article GetArticle(int id)
        {
            return _context.Articles.Find(id);
        }

        public void AddArticle(Article article)
        {
            article.CreatedAt = DateTime.Now;
            _context.Articles.Add(article);
            _context.SaveChanges();
        }

        public void UpdateArticle(Article article)
        {
            Article article2 = _context.Articles.Find(article.Id);
            article2.Title = article.Title;
            article2.Text = article.Text;
            article2.IsPublished = article.IsPublished;
            _context.SaveChanges();
        }

        public void TogglePublish(int id)
        {
            Article article = _context.Articles.Find(id);
            if (article != null)
            {
                article.IsPublished = !article.IsPublished;
                _context.SaveChanges();
            }
        }

        public void DeleteArticle(int id)
        {
            Article article = _context.Articles.Find(id);
            if (article != null)
            {
                _context.Articles.Remove(article);
                _context.SaveChanges();
            }
        }
    }
}
