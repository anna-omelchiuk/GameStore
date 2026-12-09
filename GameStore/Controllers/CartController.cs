using GameStore.Infrastructure;
using GameStore.Interfaces;
using GameStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Controllers
{
    public class CartController : Controller
    {
        private readonly IOrder _orders;

        public CartController(IOrder orders)
        {
            _orders = orders;
        }

        private Cart GetCart() => HttpContext.Session.GetJson<Cart>("Cart") ?? new Cart();
        private void SaveCart(Cart cart) => HttpContext.Session.SetJson("Cart", cart);

        private List<int> GetMyOrderIds() => HttpContext.Session.GetJson<List<int>>("MyOrders") ?? new List<int>();
        private void SaveMyOrderIds(List<int> ids) => HttpContext.Session.SetJson("MyOrders", ids);

        public IActionResult Index(string returnUrl)
        {
            ViewBag.returnUrl = returnUrl;
            return View(GetCart());
        }

        [HttpPost]
        public IActionResult AddToCart(Product product, string returnUrl)
        {
            SaveCart(GetCart().AddItem(product, 1));
            return RedirectToAction(nameof(Index), new { returnUrl });
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int productId, string returnUrl)
        {
            SaveCart(GetCart().RemoveItem(productId));
            return RedirectToAction(nameof(Index), new { returnUrl });
        }

        public IActionResult CreateOrder()
        {
            if (GetCart().Selections.Count == 0)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(new Order());
        }

        [HttpPost]
        public IActionResult CreateOrder(Order order)
        {
            Cart cart = GetCart();
            if (cart.Selections.Count == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            order.Lines = cart.Selections.Select(e => new OrderLine
            {
                ProductId = e.ProductId,
                Quantity = e.Quantity
            }).ToArray();
            _orders.AddOrder(order);

            List<int> ids = GetMyOrderIds();
            ids.Add(order.Id);
            SaveMyOrderIds(ids);

            SaveCart(new Cart());
            return RedirectToAction(nameof(Completed));
        }

        public IActionResult Completed()
        {
            HttpContext.Session.Remove("Cart");
            return View();
        }

        public IActionResult MyOrders()
        {
            return View(_orders.GetOrders(GetMyOrderIds()));
        }

        [HttpPost]
        public IActionResult DeleteMyOrder(int id)
        {
            List<int> ids = GetMyOrderIds();
            if (ids.Contains(id))
            {
                Order order = _orders.GetOrder(id);
                if (order != null)
                {
                    _orders.DeleteOrder(order);
                }
                ids.Remove(id);
                SaveMyOrderIds(ids);
            }
            return RedirectToAction(nameof(MyOrders));
        }
    }
}
