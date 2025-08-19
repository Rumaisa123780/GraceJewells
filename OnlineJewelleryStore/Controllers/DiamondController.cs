using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class DiamondController : Controller
    {

        private readonly OnlineJewelleryDbContext db;
        public DiamondController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }
        public IActionResult List()
        {
            var diamonds = db.DiamondMsts.Include(d => d.StyleCodeNavigation).ToList();
            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return View(diamonds);
            }
            else
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            
        }

        [HttpGet]
        public IActionResult Create()
        {
            // 1️⃣ Get all StyleCodes from ItemMst where ProdType = Diamond
            var allDiamondStyleCodes = db.ItemMsts
                .Include(x => x.Prod)
                .Where(x => x.Prod != null && x.Prod.ProdType == "Diamond")
                .Select(x => x.StyleCode.ToString())
                .ToList();

            // 2️⃣ Get all StyleCodes that are already used in DiamondMst
            var usedStyleCodes = db.DiamondMsts
                .Select(d => d.StyleCode.ToString())
                .ToList();

            // 3️⃣ Get only those StyleCodes that are NOT in used list
            var availableStyleCodes = allDiamondStyleCodes
                .Where(sc => !usedStyleCodes.Contains(sc))
                .Select(sc => new SelectListItem
                {
                    Value = sc,
                    Text = sc
                })
                .ToList();

            ViewBag.StyleCodes = availableStyleCodes;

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
        public IActionResult Create(DiamondMst diamond, IFormFile file)
        {
            var getimagepath = Path.GetFileName(file.FileName);
            var imagesave = Path.Combine("wwwroot/uploads/", getimagepath);

            using (var stream = new FileStream(imagesave, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            diamond.DimImg = getimagepath;

            if (ModelState.IsValid)
            {
                db.DiamondMsts.Add(diamond);
                db.SaveChanges();
                return RedirectToAction("List", "Diamond");
            }

            ViewBag.StyleCode = new SelectList(db.ItemMsts, "StyleCode", "StyleCode");
            return View(diamond);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            var diamond = db.DiamondMsts.Find(id);
            ViewBag.Items = new SelectList(db.ItemMsts, "StyleCode", "StyleCode");
            
            if (role == "admin")
            {
                return View(diamond);
            }
            else
            {
                return RedirectToAction("Login", "AdminAuth");
            }
        }

        [HttpPost]
        public IActionResult Edit(DiamondMst diamond, IFormFile file, string oldImage)
        {
            if (file != null && file.Length > 0)
            {
                var getimagepath = Path.GetFileName(file.FileName);
                var imagesave = Path.Combine("wwwroot/uploads/", getimagepath);

                using (var stream = new FileStream(imagesave, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                diamond.DimImg = getimagepath;
            }
            else
            {
                diamond.DimImg = oldImage;
            }

            db.DiamondMsts.Update(diamond);
            db.SaveChanges();

            return RedirectToAction("List", "Diamond");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var diamond = db.DiamondMsts.Find(id);

            if (diamond == null)
            {
                return NotFound();
            }

            // Delete image from wwwroot/uploads
            if (!string.IsNullOrEmpty(diamond.DimImg))
            {
                var imagePath = Path.Combine("wwwroot/Uploads", diamond.DimImg);
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            db.DiamondMsts.Remove(diamond);
            db.SaveChanges();

            return RedirectToAction("List", "Diamond");
        }


    }
}
