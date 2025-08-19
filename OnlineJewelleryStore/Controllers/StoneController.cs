using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class StoneController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public StoneController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }
        public IActionResult List()
        {
            var stone = db.StoneMsts.Include(g => g.StyleCodeNavigation).ToList();
            
            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return View(stone);
            }
            else
            {
                return RedirectToAction("Login", "AdminAuth");
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            // 1️⃣ Get all StyleCodes from ItemMst where ProdType = Stone
            var allStoneStyleCodes = db.ItemMsts
                .Include(x => x.Prod)
                .Where(x => x.Prod != null && x.Prod.ProdType == "Stone")
                .Select(x => x.StyleCode.ToString())
                .ToList();

            // 2️⃣ Get all StyleCodes that are already used in StoneMst
            var usedStyleCodes = db.StoneMsts
                .Select(s => s.StyleCode.ToString())
                .ToList();

            // 3️⃣ Get only StyleCodes that are NOT in used list
            var availableStyleCodes = allStoneStyleCodes
                .Where(sc => !usedStyleCodes.Contains(sc))
                .Select(sc => new SelectListItem
                {
                    Value = sc,
                    Text = sc
                })
                .ToList();

            ViewBag.StyleCodes = availableStyleCodes;

            // 4️⃣ Role check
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
        public IActionResult Create(StoneMst stone, IFormFile file)
        {
            var getimagepath = Path.GetFileName(file.FileName);
            var imagesave = Path.Combine("wwwroot/uploads/", getimagepath);

            using (var stream = new FileStream(imagesave, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            stone.StoneImg = getimagepath;

            if (ModelState.IsValid)
            {
                db.StoneMsts.Add(stone);
                db.SaveChanges();
                return RedirectToAction("List", "Stone");
            }

            ViewBag.StyleCode = new SelectList(db.ItemMsts, "StyleCode", "StyleCode");
            return View(stone);
        }
        public IActionResult Edit(int id)
        {
            var stone = db.StoneMsts.Find(id);
            ViewBag.StyleCode = new SelectList(db.ItemMsts, "StyleCode", "StyleCode");
            
            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return View(stone);
            }
            else
            {
                return RedirectToAction("Login", "AdminAuth");
            }
        }

        [HttpPost]
        public IActionResult Edit(StoneMst stone, IFormFile file, string oldImage)
        {
            if (file != null && file.Length > 0)
            {
                var getimagepath = Path.GetFileName(file.FileName);
                var imagesave = Path.Combine("wwwroot/uploads/", getimagepath);

                using (var stream = new FileStream(imagesave, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                stone.StoneImg = getimagepath;
            }
            else
            {
                stone.StoneImg = oldImage;
            }

            db.StoneMsts.Update(stone);
            db.SaveChanges();

            return RedirectToAction("List", "Stone");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var stone = db.StoneMsts.Find(id);

            if (stone == null)
            {
                return NotFound();
            }


            if (!string.IsNullOrEmpty(stone.StoneImg))
            {
                var imagePath = Path.Combine("wwwroot/Uploads", stone.StoneImg);
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            db.StoneMsts.Remove(stone);
            db.SaveChanges();

            return RedirectToAction("List", "Stone");
        }

    }
}
