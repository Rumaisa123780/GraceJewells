using Microsoft.AspNetCore.Mvc;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class ProductController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public ProductController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }
        public IActionResult List()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return View(db.ProdMsts.ToList());
            }
            else
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            
        }

        [HttpGet]
        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "AdminAuth");
            }
        }
        [HttpPost]
        public IActionResult Create(ProdMst product)
        {
            db.ProdMsts.Add(product);
            db.SaveChanges();
            return RedirectToAction("List", "Product");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var edit = db.ProdMsts.FirstOrDefault(p => p.ProdId == id);
            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return View(edit);
            }
            else
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            
        }
        [HttpPost]
        public IActionResult Edit(ProdMst product)
        {
            db.ProdMsts.Update(product);
            db.SaveChanges();
            return RedirectToAction("List", "Product");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var delete = db.ProdMsts.FirstOrDefault(p => p.ProdId == id);
            db.ProdMsts.Remove(delete);
            db.SaveChanges();
            return RedirectToAction("List", "Product");
        }
    }
}
