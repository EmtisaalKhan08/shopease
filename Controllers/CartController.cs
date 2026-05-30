using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase.Data;
using ShopEase.Helpers;
using ShopEase.Models;
using Microsoft.AspNetCore.Http;


namespace ShopEase.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            return View(cart);
        }

        // Increase Quantity
        public IActionResult Increase(int id)
        {
            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                item.Quantity++;
            }

            HttpContext.Session.SetObject("Cart", cart);

            return RedirectToAction("Index");
        }

        // Decrease Quantity
        public IActionResult Decrease(int id)
        {
            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                item.Quantity--;

                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                }
            }

            HttpContext.Session.SetObject("Cart", cart);

            return RedirectToAction("Index");
        }

        // Remove Product
        public IActionResult Remove(int id)
        {
            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                cart.Remove(item);
            }

            HttpContext.Session.SetObject("Cart", cart);

            return RedirectToAction("Index");
        }
        public IActionResult Checkout()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            // ❌ NOT LOGGED IN → REDIRECT TO LOGIN WITH returnUrl
            if (userId == null)
            {
                return RedirectToAction(
                  "Login",
                  "Auth",
    new { returnUrl = Url.Action("Checkout", "Cart") }
);
            }

            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            var model = new CheckoutViewModel
            {
                CartItems = cart
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult PlaceOrder(CheckoutViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            // safety check
            if (userId == null)
            {
                return RedirectToAction(
                    "Login",
                    "Auth",
                    new { returnUrl = "/Cart/Checkout" }
                );
            }

            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            if (cart.Count == 0)
                return RedirectToAction("Index");

            model.CartItems = cart;

            if (!ModelState.IsValid)
            {
                return View("Checkout", model);
            }

            var order = new Order
            {
                UserId = userId.Value,
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Address = model.Address,
                OrderDate = DateTime.Now,
                TotalAmount = cart.Sum(x => x.Price * x.Quantity),
                OrderItems = new List<OrderItem>()
            };

            foreach (var item in cart)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Price = item.Price,
                    Quantity = item.Quantity
                });
            }

            _context.Orders.Add(order);
            _context.SaveChanges();

            HttpContext.Session.Remove("Cart");

            return RedirectToAction("OrderSuccess", new { id = order.OrderId });
        }
        public IActionResult OrderSuccess(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }
    }
}