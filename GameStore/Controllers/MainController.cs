using GameStore.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Controllers
{
    public class MainController : Controller
    {
        private readonly IProduct _products;
        private readonly IArticle _articles;

        public MainController(IProduct products, IArticle articles)
        {
            _products = products;
            _articles = articles;
        }

        public IActionResult Index()
        {
            ViewBag.Articles = _articles.GetPublishedArticles(3);
            return View(_products.GetNewProducts(5));
        }
    }
}
