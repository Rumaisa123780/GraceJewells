using Microsoft.AspNetCore.Mvc;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class OrderController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public OrderController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }
        public IActionResult Order()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "UserAuth");
            }

            var order = db.OrderMsts
                .Where(c => c.UserId == userId).OrderByDescending(c => c.OrderId)
                .ToList();

            if (!order.Any())
            {
                ViewBag.Message = "You have not placed any orders yet.";
            }

            return View(order);
        }
    }
}
