using Microsoft.AspNetCore.Mvc;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class CertificationController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public CertificationController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }
        public IActionResult List()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return View(db.CertifyMsts.ToList());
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
        public IActionResult Create(CertifyMst certify)
        {
            db.CertifyMsts.Add(certify);
            db.SaveChanges();
            return RedirectToAction("List", "Certification");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            var edit = db.CertifyMsts.FirstOrDefault(c => c.CertifyId == id);
            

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
        public IActionResult Edit(CertifyMst certify)
        {
            db.CertifyMsts.Update(certify);
            db.SaveChanges();
            return RedirectToAction("List", "Certification");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var delete = db.CertifyMsts.FirstOrDefault(c => c.CertifyId == id);
            db.CertifyMsts.Remove(delete);
            db.SaveChanges();
            return RedirectToAction("List", "Certification");
        }
    }
}
