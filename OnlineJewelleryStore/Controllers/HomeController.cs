using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public HomeController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }

        public IActionResult Index()
        {
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            ViewBag.TotalUsers = db.UserRegMsts.Count();
            ViewBag.TotalCategories = db.CatMsts.Count();
            ViewBag.TotalBrands = db.BrandMsts.Count();
            ViewBag.TotalDiamondProduct = db.DiamondMsts.Count();
            ViewBag.TotalGoldProduct = db.GoldMsts.Count();
            ViewBag.TotalStoneProduct = db.StoneMsts.Count();

            ViewBag.LatestOrders = db.OrderDetailsMsts.Include(ord => ord.Order).OrderByDescending(ord => ord.OrderDetailId).Take(8).ToList();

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

        public IActionResult ExportOrdersReport()
        {
            var orders = db.OrderDetailsMsts.ToList(); // Assuming your table is Orders

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Order Report");

                // Header Row
                worksheet.Cells[1, 1].Value = "Order Detail ID";
                worksheet.Cells[1, 2].Value = "Order ID";
                worksheet.Cells[1, 3].Value = "Style Code";
                worksheet.Cells[1, 4].Value = "Product Type";
                worksheet.Cells[1, 5].Value = "Quantity";
                worksheet.Cells[1, 6].Value = "Unit Price";
                worksheet.Cells[1, 7].Value = "SubTotal";

                int row = 2;

                foreach (var order in orders)
                {
                    worksheet.Cells[row, 1].Value = order.OrderDetailId;
                    worksheet.Cells[row, 2].Value = order.OrderId;
                    worksheet.Cells[row, 3].Value = order.StyleCode;
                    worksheet.Cells[row, 4].Value = order.ProductType;
                    worksheet.Cells[row, 5].Value = order.Quantity;
                    worksheet.Cells[row, 6].Value = order.UnitPrice;
                    worksheet.Cells[row, 6].Value = order.SubTotal;
                    //worksheet.Cells[row, 7].Value = order.OrderDate.ToString("yyyy-MM-dd");

                    row++;
                }

                worksheet.Cells[1, 1, row - 1, 7].AutoFitColumns();
                worksheet.Cells[1, 1, 1, 7].Style.Font.Bold = true;

                var stream = new MemoryStream(package.GetAsByteArray());

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OrdersReport.xlsx");
            }

        }



    }
}
