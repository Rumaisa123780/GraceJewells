using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class AdminAuthController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public AdminAuthController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }

        public IActionResult Register()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public IActionResult Register(AdminLoginMst adminlogin)
        {
            if (db.AdminLoginMsts.Any(u => u.UserName == adminlogin.UserName))
            {
                ModelState.AddModelError("UserName", "Username already exists.");
                return View();
            }

            var hasher = new PasswordHasher<AdminLoginMst>();
            adminlogin.Password = hasher.HashPassword(adminlogin, adminlogin.Password);
            adminlogin.ProfileImage = "default-user.png";
            db.AdminLoginMsts.Add(adminlogin);
            db.SaveChanges();
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "admin")
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return View();
            }
            
        }

        [HttpPost]
        public IActionResult Login(AdminLoginMst adminlogin)
        {
            if (string.IsNullOrWhiteSpace(adminlogin.UserName) || string.IsNullOrWhiteSpace(adminlogin.Password))
            {
                ViewBag.Error = "Username and password are required.";
                return View();
            }

            var admin = db.AdminLoginMsts.FirstOrDefault(a => a.UserName == adminlogin.UserName);

            if (admin != null)
            {
                var hasher = new PasswordHasher<AdminLoginMst>();
                var result = hasher.VerifyHashedPassword(admin, admin.Password, adminlogin.Password);

                if (result == PasswordVerificationResult.Success)
                {
                    HttpContext.Session.SetString("UserName", admin.UserName);
                    HttpContext.Session.SetInt32("UserId", admin.UserId);
                    HttpContext.Session.SetString("Role", admin.Role);
                    HttpContext.Session.SetString("ProfileImage", admin.ProfileImage ?? "default-user.png");

                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        public IActionResult Logout()
        {
            var role = HttpContext.Session.GetString("Role");

            HttpContext.Session.Clear();
            HttpContext.Session.Remove("UserId");
            HttpContext.Session.Remove("Role");
            HttpContext.Session.Remove("UserName");

            if (role == "admin")
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return RedirectToAction("Login", "AdminAuth");
            }

            
        }

        [HttpGet]
        public IActionResult AdminProfile()
        {
            int? user_id = HttpContext.Session.GetInt32("UserId");
            if(user_id == null)
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            var user = db.AdminLoginMsts.FirstOrDefault(u => u.UserId == user_id);
            return View(user);
        }

        [HttpPost]

        public IActionResult AdminProfile(AdminLoginMst adminLogin, IFormFile file)
        {
            int? userid = HttpContext.Session.GetInt32("UserId");
            if (userid == null)
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            var user = db.AdminLoginMsts.FirstOrDefault(u => u.UserId == userid);
            if (user == null)
                return NotFound();
            user.UserName = adminLogin.UserName;
            if (file != null && file.Length > 0)
            {
                var fileName = Path.GetFileName(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                user.ProfileImage = fileName;
                HttpContext.Session.SetString("ProfileImage", fileName);
            }
            HttpContext.Session.SetString("UserName", user.UserName);
            db.SaveChanges();
            return RedirectToAction("Index", "Home");

        }








    }
}
