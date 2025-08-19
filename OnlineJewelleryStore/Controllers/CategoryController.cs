using Microsoft.AspNetCore.Mvc;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class CategoryController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public CategoryController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }
        public IActionResult List()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return View(db.CatMsts.ToList());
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
        public IActionResult Create(CatMst category)
        {
            db.CatMsts.Add(category);
            db.SaveChanges();
            return RedirectToAction("List","Category");
        }
        [HttpGet]
        public IActionResult Edit(int id) {
            var role = HttpContext.Session.GetString("Role");
            var edit = db.CatMsts.FirstOrDefault(c => c.CatId == id);
            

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
        public IActionResult Edit(CatMst category)
        {
            db.CatMsts.Update(category);
            db.SaveChanges();
            return RedirectToAction("List","Category");
        }
        [HttpGet]
        public IActionResult Delete(int id) {
            var delete = db.CatMsts.FirstOrDefault(c => c.CatId == id);
            db.CatMsts.Remove(delete);
            db.SaveChanges();
            return RedirectToAction("List", "Category");
        }

    }
}
