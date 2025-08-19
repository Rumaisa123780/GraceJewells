using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class UserAuthController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public UserAuthController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }

        [HttpGet]
        public IActionResult Register()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "user")
            {
                return RedirectToAction("Index", "User");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]

        public IActionResult Register(UserRegMst UserReg)
        {
            if (db.UserRegMsts.Any(u => u.Email == UserReg.Email))
            {
                ModelState.AddModelError("Email", "Email already exists.");
                return View();
            }

            var hasher = new PasswordHasher<UserRegMst>();
            UserReg.Password = hasher.HashPassword(UserReg, UserReg.Password);
            UserReg.ProfileImage = "default-user.png";
            db.UserRegMsts.Add(UserReg);
            db.SaveChanges();
            return RedirectToAction("Login", "UserAuth");
        }

        [HttpGet]
        public IActionResult Login()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "user")
            {
                return RedirectToAction("Index", "User");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]

        public IActionResult Login(UserRegMst UserReg)
        {
            if (string.IsNullOrWhiteSpace(UserReg.Email) || string.IsNullOrWhiteSpace(UserReg.Password))
            {
                ViewBag.Error = "Please enter both email and password.";
                return View();
            }

            var user = db.UserRegMsts.FirstOrDefault(u => u.Email == UserReg.Email);

            if (user != null)
            {
                var hasher = new PasswordHasher<UserRegMst>();
                var result = hasher.VerifyHashedPassword(user, user.Password, UserReg.Password);

                if (result == PasswordVerificationResult.Success)
                {
                    HttpContext.Session.SetInt32("UserId", user.UserId);
                    HttpContext.Session.SetString("Name", user.Fname);
                    HttpContext.Session.SetString("Email", user.Email);
                    HttpContext.Session.SetString("Role", user.Role);
                    HttpContext.Session.SetString("ProfileImage", user.ProfileImage ?? "default-user.png");

                    return RedirectToAction("Index", "User");
                }
            }

            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        public IActionResult Logout()
        {
            var role = HttpContext.Session.GetString("Role");
            HttpContext.Session.Clear();
            HttpContext.Session.Remove("UserId");
            HttpContext.Session.Remove("Role");
            HttpContext.Session.Remove("Name");
            HttpContext.Session.Remove("Email");
            if (role == "user")
            {
                return RedirectToAction("Index", "User");
            }
            else
            {
                return RedirectToAction("Login", "UserAuth");
            }
        }

        [HttpGet]
        public IActionResult Profile()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "UserAuth");

            var user = db.UserRegMsts.FirstOrDefault(u => u.UserId == userId);
            return View(user);
        }

        [HttpPost]
        public IActionResult Profile(UserRegMst userReg, IFormFile file)
        {

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "UserAuth");

            var user = db.UserRegMsts.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
                return NotFound();

            user.Fname = userReg.Fname;
            user.Lname = userReg.Lname;
            user.MobileNo = userReg.MobileNo;
            user.Address = userReg.Address;
            user.City = userReg.City;
            user.State = userReg.State;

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

            HttpContext.Session.SetString("Name", user.Fname);

            db.SaveChanges();
            return RedirectToAction("Index", "User");

        }

    }
}
