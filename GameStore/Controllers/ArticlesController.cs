using GameStore.Interfaces;
using GameStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly IArticle _articles;

        public ArticlesController(IArticle articles)
        {
            _articles = articles;
        }

        public IActionResult Index()
        {
            return View(_articles.GetAllArticles());
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            return View(id == 0 ? new Article() : _articles.GetArticle(id));
        }

        [HttpPost]
        public IActionResult Edit(Article article)
        {
            if (article.Id == 0)
            {
                _articles.AddArticle(article);
            }
            else
            {
                _articles.UpdateArticle(article);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Publish(int id)
        {
            _articles.TogglePublish(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _articles.DeleteArticle(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
