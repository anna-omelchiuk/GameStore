using GameStore.Data;
using GameStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Components
{
    public class TopProductsViewComponent : ViewComponent
    {
        private readonly ApplicationContext _context;

        public TopProductsViewComponent(ApplicationContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            List<TopProduct> top = _context.OrderLines
                .Where(l => l.Quantity > 0)
                .GroupBy(l => new { l.ProductId, l.Product.Name, CategoryName = l.Product.Category.Name })
                .OrderByDescending(g => g.Count())
                .Take(10)
                .Select(g => new TopProduct
                {
                    Name = g.Key.Name,
                    CategoryName = g.Key.CategoryName,
                    OrdersCount = g.Count()
                }).ToList();

            return View(top);
        }
    }
}
