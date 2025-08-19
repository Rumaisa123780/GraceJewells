using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class SearchController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public SearchController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }
        public IActionResult Search(string search)
        {
            ViewBag.SearchTerm = search;

            var items = db.ItemMsts
                .Include(i => i.Cat)
                .Include(i => i.Brand)
                .Include(i => i.Prod)
                .Include(i => i.Certify)
                .Include(i => i.DiamondMsts)
                .Include(i => i.GoldMsts)
                .Include(i => i.StoneMsts)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                items = items.Where(i =>
                    (i.Cat != null && i.Cat.CatName.Contains(search)) ||
                    (i.Prod != null && i.Prod.ProdType.Contains(search)) ||
                    (i.Brand != null && i.Brand.BrandType.Contains(search)) ||
                    (i.Certify != null && i.Certify.CertifyType.Contains(search)) ||
                    i.DiamondMsts.Any(d => d.DimName.Contains(search)) ||
                    i.DiamondMsts.Any(d => d.DimQlty.Contains(search)) ||
                    i.GoldMsts.Any(g => g.GoldName.Contains(search)) ||
                    i.GoldMsts.Any(g => g.GoldCarat.Contains(search)) ||
                    i.StoneMsts.Any(s => s.StoneName.Contains(search))||
                    i.StoneMsts.Any(s => s.StoneQuality.Contains(search))||
                    i.DiamondMsts.Any(d => d.DimAmt.ToString().Contains(search)) ||
                    i.GoldMsts.Any(g => g.GoldAmt.ToString().Contains(search)) ||
                    i.StoneMsts.Any(s => s.StoneAmt.ToString().Contains(search))
                );
            }

            return View(items.ToList());

        }
    }
}
