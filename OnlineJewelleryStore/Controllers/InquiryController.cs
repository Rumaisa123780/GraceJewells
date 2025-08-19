using Microsoft.AspNetCore.Mvc;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class InquiryController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public InquiryController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }
        public IActionResult Inquiry()
        {
            var inquiry = db.Inquiries.OrderByDescending(i => i.InquiryId).ToList();
            return View(inquiry);
        }
    }
}
