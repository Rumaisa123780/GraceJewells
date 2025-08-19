using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class GoldController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public GoldController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }
        public IActionResult List()
        {
            var gold = db.GoldMsts.Include(g => g.StyleCodeNavigation).ToList();
            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return View(gold);
            }
            else
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            
        }

        [HttpGet]
        public IActionResult Create()
        {
            // 1️⃣ Get all StyleCodes from ItemMst where ProdType = "Gold"
            var allGoldStyleCodes = db.ItemMsts
                .Include(x => x.Prod)
                .Where(x => x.Prod != null && x.Prod.ProdType == "Gold")
                .Select(x => x.StyleCode.ToString())
                .ToList();

            // 2️⃣ Get all StyleCodes already used in GoldMst
            var usedStyleCodes = db.GoldMsts
                .Select(g => g.StyleCode.ToString())
                .ToList();

            // 3️⃣ Filter only those StyleCodes which are NOT already used
            var availableStyleCodes = allGoldStyleCodes
                .Where(sc => !usedStyleCodes.Contains(sc))
                .Select(sc => new SelectListItem
                {
                    Value = sc,
                    Text = sc
                })
                .ToList();

            // Send available codes to View
            ViewBag.StyleCodes = availableStyleCodes;

            // 4️⃣ Check if user is admin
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
        public IActionResult Create(GoldMst gold, IFormFile file)
        {
            var getimagepath = Path.GetFileName(file.FileName);
            var imagesave = Path.Combine("wwwroot/uploads/", getimagepath);

            using (var stream = new FileStream(imagesave, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            gold.GoldImg = getimagepath;

            if (ModelState.IsValid)
            {
                db.GoldMsts.Add(gold);
                db.SaveChanges();
                return RedirectToAction("List", "Gold");
            }

            ViewBag.StyleCode = new SelectList(db.ItemMsts, "StyleCode", "StyleCode");
            return View(gold);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var gold = db.GoldMsts.Find(id);
            ViewBag.StyleCode = new SelectList(db.ItemMsts, "StyleCode", "StyleCode");
            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return View(gold);
            }
            else
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            
        }

        [HttpPost]
        public IActionResult Edit(GoldMst gold, IFormFile file, string oldImage)
        {
            if (file != null && file.Length > 0)
            {
                var getimagepath = Path.GetFileName(file.FileName);
                var imagesave = Path.Combine("wwwroot/uploads/", getimagepath);

                using (var stream = new FileStream(imagesave, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                gold.GoldImg = getimagepath;
            }
            else
            {
                gold.GoldImg = oldImage;
            }

            db.GoldMsts.Update(gold);
            db.SaveChanges();

            return RedirectToAction("List", "Gold");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var gold = db.GoldMsts.Find(id);

            if (gold == null)
            {
                return NotFound();
            }

            
            if (!string.IsNullOrEmpty(gold.GoldImg))
            {
                var imagePath = Path.Combine("wwwroot/Uploads", gold.GoldImg);
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            db.GoldMsts.Remove(gold);
            db.SaveChanges();

            return RedirectToAction("List", "Gold");
        }

    }
}
