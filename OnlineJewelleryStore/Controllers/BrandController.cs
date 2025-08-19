using Microsoft.AspNetCore.Mvc;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class BrandController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public BrandController(OnlineJewelleryDbContext _db)
        {
            db = _db;   
        }


        public IActionResult List()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return View(db.BrandMsts.ToList());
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
        public IActionResult Create(BrandMst brand)
        {
            db.BrandMsts.Add(brand);
            db.SaveChanges();
            return RedirectToAction("List", "Brand");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var delete = db.BrandMsts.FirstOrDefault(b => b.BrandId == id);
            db.BrandMsts.Remove(delete);
            db.SaveChanges();
            return RedirectToAction("List", "Brand");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            var edit = db.BrandMsts.FirstOrDefault(b => b.BrandId == id);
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
        public IActionResult Edit(BrandMst brands)
        {
            db.BrandMsts.Update(brands);
            db.SaveChanges();
            return RedirectToAction("List", "Brand");
        }
    }
}
