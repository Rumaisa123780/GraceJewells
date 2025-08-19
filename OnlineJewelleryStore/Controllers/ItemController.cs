using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class ItemController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public ItemController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }

        public IActionResult List()
        {
            ViewBag.Categories = new SelectList(db.CatMsts.ToList(), "CatId", "CatName");
            ViewBag.Brands = new SelectList(db.BrandMsts.ToList(), "BrandId", "BrandType");
            ViewBag.Certification = new SelectList(db.CertifyMsts.ToList(), "CertifyId", "CertifyType");
            ViewBag.ProductType = new SelectList(db.ProdMsts.ToList(), "ProdId", "ProdType");

            var items = db.ItemMsts
        .Include(i => i.Brand)
        .Include(i => i.Cat)
        .Include(i => i.Certify)
        .Include(i => i.Prod)
        .ToList();

            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return View(items);
            }
            else
            {
                return RedirectToAction("Login", "AdminAuth");
            }

            
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(db.CatMsts, "CatId", "CatName");
            ViewBag.Brands = new SelectList(db.BrandMsts, "BrandId", "BrandType");
            ViewBag.Certification = new SelectList(db.CertifyMsts, "CertifyId", "CertifyType");
            ViewBag.ProductType = new SelectList(db.ProdMsts, "ProdId", "ProdType");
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
        public IActionResult Create(ItemMst item)
        {
            db.ItemMsts.Add(item);
            db.SaveChanges();
            return RedirectToAction("List", "Item");
        }

        [HttpGet]
        public IActionResult Edit(int? stylecode)
        {
            if (stylecode == null)
            {
                return NotFound();
            }

            var edit = db.ItemMsts.FirstOrDefault(i => i.StyleCode == stylecode);
            if (edit == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(db.CatMsts, "CatId", "CatName", edit.CatId);
            ViewBag.Brands = new SelectList(db.BrandMsts, "BrandId", "BrandType", edit.BrandId);
            ViewBag.Certification = new SelectList(db.CertifyMsts, "CertifyId", "CertifyType", edit.CertifyId);
            ViewBag.ProductType = new SelectList(db.ProdMsts, "ProdId", "ProdType", edit.ProdId);

            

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
        public IActionResult Edit(ItemMst item)
        {
            if (ModelState.IsValid)
            {
                db.ItemMsts.Update(item);
                db.SaveChanges();
                return RedirectToAction("List");
            }

            // agar validation fail ho jaye to dropdowns ko dobara set karo
            ViewBag.Categories = new SelectList(db.CatMsts, "CatId", "CatName", item.CatId);
            ViewBag.Brands = new SelectList(db.BrandMsts, "BrandId", "BrandType", item.BrandId);
            ViewBag.Certification = new SelectList(db.CertifyMsts, "CertifyId", "CertifyType", item.CertifyId);
            ViewBag.ProductType = new SelectList(db.ProdMsts, "ProdId", "ProdType", item.ProdId);

            return View(item);
        }


        public IActionResult Delete(int stylecode)
        {
            var item = db.ItemMsts.FirstOrDefault(i => i.StyleCode == stylecode);

            if (item == null)
            {
                return NotFound();
            }

            // Check if item is linked
            bool hasDiamonds = db.DiamondMsts.Any(d => d.StyleCode == stylecode);
            bool hasGolds = db.GoldMsts.Any(g => g.StyleCode == stylecode);
            bool hasStones = db.StoneMsts.Any(s => s.StyleCode == stylecode);

            if (hasDiamonds || hasGolds || hasStones)
            {
                TempData["ErrorMessage"] = "❌ Cannot delete this item. It has associated products (Diamond, Gold, or Stone).";
                return RedirectToAction("List", "Item");
            }

            db.ItemMsts.Remove(item);
            db.SaveChanges();

            TempData["SuccessMessage"] = "✅ Item deleted successfully.";
            return RedirectToAction("List", "Item");
        }



    }
}
