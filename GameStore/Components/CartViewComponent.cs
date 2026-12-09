using GameStore.Infrastructure;
using GameStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Components
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            Cart cart = HttpContext.Session.GetJson<Cart>("Cart");
            return View(cart);
        }
    }
}
