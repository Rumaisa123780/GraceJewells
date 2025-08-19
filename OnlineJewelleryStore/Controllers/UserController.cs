using System.Net.Mail;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineJewelleryStore.Models;

namespace OnlineJewelleryStore.Controllers
{
    public class UserController : Controller
    {
        private readonly OnlineJewelleryDbContext db;
        public UserController(OnlineJewelleryDbContext _db)
        {
            db = _db;
        }
        public IActionResult Index()
        {
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            
                // 👇 Load latest products only if no search
                ViewBag.LatestDiamonds = db.DiamondMsts
                    .OrderByDescending(d => d.DimId)
                    .Take(3)
                    .ToList();

                ViewBag.LatestGolds = db.GoldMsts
                    .OrderByDescending(g => g.GoldId)
                    .Take(3)
                    .ToList();

                ViewBag.LatestStones = db.StoneMsts
                    .OrderByDescending(s => s.StoneId)
                    .Take(3)
                    .ToList();
           

            return View();
        }

        public IActionResult Diamond(int? categoryId)
        {
            var diamond = db.DiamondMsts
       .Include(d => d.StyleCodeNavigation)
       .ThenInclude(i => i.Prod)
       .Include(d => d.StyleCodeNavigation.Cat)
       .Where(d => d.StyleCodeNavigation.Prod.ProdType == "Diamond");

            if (categoryId.HasValue)
            {
                diamond = diamond
                    .Where(d => d.StyleCodeNavigation.CatId == categoryId.Value);

                if (!diamond.Any())
                {
                    ViewBag.Error = "No products found for this category";
                }

            }
            ViewBag.Categories = new SelectList(db.CatMsts.ToList(), "CatId", "CatName", categoryId);
            return View(diamond.ToList());
        }

        public IActionResult Gold(int? categoryId)
        {
            var gold = db.GoldMsts
        .Include(g => g.StyleCodeNavigation)
        .ThenInclude(i => i.Prod)
        .Include(g => g.StyleCodeNavigation.Cat)
        .Where(g => g.StyleCodeNavigation.Prod.ProdType == "Gold");

            if (categoryId.HasValue)
            {
                gold = gold
                    .Where(g => g.StyleCodeNavigation.CatId == categoryId.Value);

                if (!gold.Any())
                {
                    ViewBag.Error = "No products found for this category";
                }
            }


            ViewBag.Categories = new SelectList(db.CatMsts.ToList(), "CatId", "CatName", categoryId);
            return View(gold.ToList());
        }

        public IActionResult Stone(int? categoryId)
        {
            var stone = db.StoneMsts
       .Include(s => s.StyleCodeNavigation)
       .ThenInclude(i => i.Prod)
       .Include(s => s.StyleCodeNavigation.Cat)
       .Where(s => s.StyleCodeNavigation.Prod.ProdType == "Stone");

            if (categoryId.HasValue)
            {
                stone = stone
                    .Where(s => s.StyleCodeNavigation.CatId == categoryId.Value);

                if (!stone.Any())
                {
                    ViewBag.Error = "No products found for this category";
                }

            }
            ViewBag.Categories = new SelectList(db.CatMsts.ToList(), "CatId", "CatName", categoryId);
            return View(stone.ToList());
        }


        public IActionResult DiamondSingleProduct(int id)
        {
            var diamonddetail = db.DiamondMsts
       .Include(d => d.StyleCodeNavigation)
           .ThenInclude(i => i.Brand)
       .Include(d => d.StyleCodeNavigation)
           .ThenInclude(i => i.Cat)
       .Include(d => d.StyleCodeNavigation)
           .ThenInclude(i => i.Certify)
       .FirstOrDefault(d => d.DimId == id);

            return View(diamonddetail);
        }
        public IActionResult GoldSingleProduct(int id) {
            var golddetail = db.GoldMsts
      .Include(g => g.StyleCodeNavigation)
          .ThenInclude(i => i.Brand)
      .Include(g => g.StyleCodeNavigation)
          .ThenInclude(i => i.Cat)
      .Include(g => g.StyleCodeNavigation)
          .ThenInclude(i => i.Certify)
      .FirstOrDefault(g => g.GoldId == id);

            return View(golddetail);
        }

        public IActionResult StoneSingleProduct(int id)
        {
            var stonedetail = db.StoneMsts
      .Include(s => s.StyleCodeNavigation)
          .ThenInclude(i => i.Brand)
      .Include(s => s.StyleCodeNavigation)
          .ThenInclude(i => i.Cat)
      .Include(s => s.StyleCodeNavigation)
          .ThenInclude(i => i.Certify)
      .FirstOrDefault(s => s.StoneId == id);

            return View(stonedetail);
        }

        [HttpPost]
        public IActionResult AddToCart(int styleCode, string productType, int productQuantity)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "UserAuth");
            }

            var cartItem = db.CartMsts
                .FirstOrDefault(c => c.UserId == userId && c.StyleCode == styleCode && c.ProductType == productType);

            if (cartItem != null)
            {
                cartItem.Quantity += productQuantity;
            }
            else
            {
                db.CartMsts.Add(new CartMst
                {
                    UserId = userId.Value,
                    StyleCode = styleCode,
                    ProductType = productType,
                    Quantity = productQuantity
                });
            }

            db.SaveChanges();
            return RedirectToAction("Cart");
        }

        public IActionResult Cart()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "UserAuth");
            }

            var cartItems = db.CartMsts
                .Where(c => c.UserId == userId)
                .ToList();

            var cartDetails = new List<CartViewModel>();

            foreach (var item in cartItems)
            {
                if (item.ProductType == "Diamond")
                {
                    var product = db.DiamondMsts.FirstOrDefault(d => d.StyleCode == item.StyleCode);
                    if (product != null)
                    {
                        cartDetails.Add(new CartViewModel
                        {
                            StyleCode = item.StyleCode,
                            ProductType = item.ProductType,
                            ProductName = product.DimName,
                            Image = product.DimImg,
                            Price = (decimal)product.DimAmt,
                            Quantity = item.Quantity,
                            Total = (decimal)(product.DimAmt * item.Quantity)
                        });
                    }
                }
                else if (item.ProductType == "Gold")
                {
                    var product = db.GoldMsts.FirstOrDefault(g => g.StyleCode == item.StyleCode);
                    if (product != null)
                    {
                        cartDetails.Add(new CartViewModel
                        {
                            StyleCode = item.StyleCode,
                            ProductType = item.ProductType,
                            ProductName = product.GoldName,
                            Image = product.GoldImg,
                            Price = (decimal)product.GoldAmt,
                            Quantity = item.Quantity,
                            Total = (decimal)(product.GoldAmt * item.Quantity)
                        });
                    }
                }
                else if (item.ProductType == "Stone")
                {
                    var product = db.StoneMsts.FirstOrDefault(s => s.StyleCode == item.StyleCode);
                    if (product != null)
                    {
                        cartDetails.Add(new CartViewModel
                        {
                            StyleCode = item.StyleCode,
                            ProductType = item.ProductType,
                            ProductName = product.StoneName,
                            Image = product.StoneImg,
                            Price = (decimal)product.StoneAmt,
                            Quantity = item.Quantity,
                            Total = (decimal)(product.StoneAmt * item.Quantity)
                        });
                    }
                }
            }

            if (cartItems == null || !cartItems.Any())
            {
                ViewBag.Message = "Your cart is empty.";
            }

            return View(cartDetails);
        }

        public IActionResult RemoveFromCart(int styleCode, string productType)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "UserAuth");
            }

            var cartItem = db.CartMsts.FirstOrDefault(c => c.UserId == userId &&
                                                            c.StyleCode == styleCode &&
                                                            c.ProductType == productType);
            if (cartItem != null)
            {
                db.CartMsts.Remove(cartItem);
                db.SaveChanges();
            }

            return RedirectToAction("Cart");
        }

        public IActionResult Checkout()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "UserAuth");
            }

            var cartItems = db.CartMsts.Where(c => c.UserId == userId).ToList();

            var cartDetails = new List<CartViewModel>();

            foreach (var item in cartItems)
            {
                if (item.ProductType == "Diamond")
                {
                    var product = db.DiamondMsts.FirstOrDefault(p => p.StyleCode == item.StyleCode);
                    if (product != null)
                    {
                        cartDetails.Add(new CartViewModel
                        {
                            StyleCode = item.StyleCode,
                            ProductType = item.ProductType,
                            ProductName = product.DimName,
                            Image = product.DimImg,
                            Price = (decimal)product.DimAmt,
                            Quantity = item.Quantity,
                            Total = (decimal)(product.DimAmt * item.Quantity)
                        });
                    }
                }
                else if (item.ProductType == "Gold")
                {
                    var product = db.GoldMsts.FirstOrDefault(p => p.StyleCode == item.StyleCode);
                    if (product != null)
                    {
                        cartDetails.Add(new CartViewModel
                        {
                            StyleCode = item.StyleCode,
                            ProductType = item.ProductType,
                            ProductName = product.GoldName,
                            Image = product.GoldImg,
                            Price = (decimal)product.GoldAmt,
                            Quantity = item.Quantity,
                            Total = (decimal)(product.GoldAmt * item.Quantity)
                        });
                    }
                }
                else if (item.ProductType == "Stone")
                {
                    var product = db.StoneMsts.FirstOrDefault(p => p.StyleCode == item.StyleCode);
                    if (product != null)
                    {
                        cartDetails.Add(new CartViewModel
                        {
                            StyleCode = item.StyleCode,
                            ProductType = item.ProductType,
                            ProductName = product.StoneName,
                            Image = product.StoneImg,
                            Price = (decimal)product.StoneAmt,
                            Quantity = item.Quantity,
                            Total = (decimal)(product.StoneAmt * item.Quantity)
                        });
                    }
                }
            }

            ViewBag.CartItems = cartDetails;
            ViewBag.TotalAmount = cartDetails.Sum(x => x.Total);

            return View();
        }

        [HttpPost]
        public IActionResult PlaceOrder(OrderMst order)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "UserAuth");
            }

            var cartItems = db.CartMsts.Where(c => c.UserId == userId).ToList();

            if (!cartItems.Any())
            {
                TempData["Error"] = "Cart is empty!";
                return RedirectToAction("Cart");
            }

            var orderDetails = new List<OrderDetailsMst>();
            decimal totalAmount = 0;

            foreach (var item in cartItems)
            {
                decimal unitPrice = 0;

                if (item.ProductType == "Diamond")
                {
                    unitPrice = (decimal)(db.DiamondMsts.FirstOrDefault(p => p.StyleCode == item.StyleCode)?.DimAmt ?? 0);
                }
                else if (item.ProductType == "Gold")
                {
                    unitPrice = (decimal)(db.GoldMsts.FirstOrDefault(p => p.StyleCode == item.StyleCode)?.GoldAmt ?? 0);
                }
                else if (item.ProductType == "Stone")
                {
                    unitPrice = (decimal)(db.StoneMsts.FirstOrDefault(p => p.StyleCode == item.StyleCode)?.StoneAmt ?? 0);
                }

                var subTotal = unitPrice * item.Quantity;
                totalAmount += subTotal;

                orderDetails.Add(new OrderDetailsMst
                {
                    StyleCode = item.StyleCode,
                    ProductType = item.ProductType,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice,
                    SubTotal = subTotal
                });
            }

            var newOrder = new OrderMst
            {
                UserId = userId.Value,
                OrderId = order.OrderId,
                OrderDate = DateTime.Now,
                FullName = order.FullName,
                Address = order.Address,
                City = order.City,
                TotalAmount = totalAmount,
                OrderDetailsMsts = orderDetails
            };

            db.OrderMsts.Add(newOrder);

            // Remove cart items after placing order
            db.CartMsts.RemoveRange(cartItems);

            db.SaveChanges();

            var user = db.UserRegMsts.FirstOrDefault(u => u.UserId == userId);
            if (user != null && !string.IsNullOrEmpty(user.Email))
            {
                try
                {
                    MailMessage message = new MailMessage();

                    message.From = new MailAddress("muneeb004hassan006@gmail.com");//Replace with sender email

                    message.To.Add(user.Email); // Customer's email

                    message.Subject = "Order Confirmation - Order #" + newOrder.OrderId;

                    message.Body = $"Dear {newOrder.FullName},\n\n" +
                    $"Thank you for placing your order #{newOrder.OrderId} on {newOrder.OrderDate:dd MMM yyyy} at Grace Jewells.\n\n" +
                    $"We're excited to let you know that your order has been received and is currently being processed.\n\n" +
                    $"🧾 *Order Summary:*\n" +
                    $"Order ID: {newOrder.OrderId}\n" +
                    $"Order Date: {newOrder.OrderDate:dd MMM yyyy}\n" +
                    $"Total Amount: ₹{newOrder.TotalAmount}\n\n" +
                    $"📦 You will receive a confirmation email with tracking details once your order has been shipped.\n\n" +
                    $"Thank you for choosing Grace Jewells. We truly appreciate your trust in us!\n\n" +
                    $"Warm regards,\n" +
                    $"Grace Jewells Team";

                    SmtpClient smtp = new SmtpClient("smtp.gmail.com")
                    {
                        Port = 587,
                        Credentials = new NetworkCredential("muneeb004hassan006@gmail.com", "pouw gmed wqlr coah"),
                        EnableSsl = true,
                    };

                    smtp.Send(message);
                }
                catch (Exception ex)
                {
                    // Optionally log the error or show a message
                    TempData["Error"] = "Order placed but failed to send confirmation email.";
                }
            }


            TempData["Success"] = "Order placed successfully!";
            return RedirectToAction("Confirmation" , "User");
        }

        public IActionResult Confirmation()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "UserAuth");
            }
            else
            {
                return View();
            }
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Blog()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Contact(Inquiry model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "UserAuth");
            }

            model.UserId = userId.Value;
            model.CreatedDate = DateTime.Now;

            db.Inquiries.Add(model);  
            db.SaveChanges();

            ViewBag.Message = "Message submitted successfully.";

            ModelState.Clear();
            return View(new Inquiry());
        }

    }
}
