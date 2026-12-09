using GameStore.Interfaces;
using GameStore.Models;
using GameStore.Models.Pages;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ICategory _categories;

        public CategoriesController(ICategory categories)
        {
            _categories = categories;
        }

        public IActionResult Index(QueryOptions options)
        {
            return View(_categories.GetCategories(options));
        }

        [HttpPost]
        public IActionResult AddCategory(Category category)
        {
            _categories.AddCategory(category);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult EditCategory(int id, QueryOptions options)
        {
            ViewBag.EditId = id;
            return View(nameof(Index), _categories.GetCategories(options));
        }

        [HttpPost]
        public IActionResult UpdateCategory(Category category)
        {
            _categories.UpdateCategory(category);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult DeleteCategory(Category category)
        {
            _categories.DeleteCategory(category);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult UpdateAll(QueryOptions options)
        {
            ViewBag.UpdateAll = true;
            return View(nameof(Index), _categories.GetCategories(options));
        }

        [HttpPost]
        public IActionResult UpdateAll(Category[] categories)
        {
            _categories.UpdateAll(categories);
            return RedirectToAction(nameof(Index));
        }
    }
}
