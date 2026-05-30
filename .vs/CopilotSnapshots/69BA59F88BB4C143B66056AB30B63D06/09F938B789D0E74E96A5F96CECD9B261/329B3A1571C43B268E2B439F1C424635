using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Helpers;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace ShopEase.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            var products = _context.Products
                .Include(p => p.Category)
                .ToList();

            return View(products);
        }

        [HttpGet]
        public IActionResult Image(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
                return NotFound();

            var fileName = !string.IsNullOrEmpty(product.ImageFileName) ? product.ImageFileName : $"product-{id}.jpg";
            var path = Path.Combine(_env.WebRootPath, "images", fileName);

            if (!System.IO.File.Exists(path))
                return NotFound();

            var ext = Path.GetExtension(path).ToLowerInvariant();
            var contentType = ext switch
            {
                ".jpg" or ".jpeg" or ".jfif" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                _ => "application/octet-stream",
            };

            return PhysicalFile(path, contentType);
        }

        public IActionResult Details(int id)
        {
            var product = _context.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            List<string> features = new();

            // Select features based on Category name (case-insensitive).
            var catName = (product.Category?.CategoryName ?? string.Empty).Trim().ToLowerInvariant();

            if (catName.Contains("cloth") || catName.Contains("clothing") || catName.Contains("men") || catName.Contains("women"))
            {
                // Clothing features
                features.Add("Breathable, high-quality fabrics for all-day comfort");
                features.Add("Multiple size and fit options for a tailored look");
                features.Add("Durable stitching and reinforced seams for long life");
                features.Add("Easy-care materials (machine washable, colorfast)");
                features.Add("Contemporary styles with classic wardrobe staples");
            }
            else if (catName.Contains("beauty") || catName.Contains("skincare") || catName.Contains("makeup"))
            {
                // Beauty features
                features.Add("Dermatologist-tested and suitable for sensitive skin");
                features.Add("Formulated with high-quality, skin-friendly ingredients");
                features.Add("Gentle, non-irritating textures with fast absorption");
                features.Add("Clinically-evidenced benefits and visible results");
                features.Add("Cruelty-free and responsibly sourced formulations");
            }
            else if (catName.Contains("perfume") || catName.Contains("fragrance") || catName.Contains("scent"))
            {
                // Perfume / Fragrance features
                features.Add("Long-lasting scent with balanced top, heart and base notes");
                features.Add("High-quality essences with excellent projection and longevity");
                features.Add("Available in multiple concentrations (EDT, EDP)");
                features.Add("Elegantly packaged for gifting and display");
                features.Add("Alcohol-balanced formulas and skin-safe application");
            }
            else
            {
                // Generic fallback for any other category
                features.Add("High-quality product crafted to meet customer expectations");
                features.Add("Carefully tested for quality and durability");
                features.Add("Backed by customer support and return policy");
            }

            ViewBag.Features = features;

            return View(product);
        }

        // 🛒 ORIGINAL ADD TO CART
        [HttpPost]
        public IActionResult AddToCart(int id, int quantity)
        {
            var product = _context.Products
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            var existingItem = cart.FirstOrDefault(c => c.ProductId == id);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Price = product.Price,
                    Quantity = quantity
                });
            }

            HttpContext.Session.SetObject("Cart", cart);

            return Json(new { success = true, message = "Added to cart" });
        }
    }
}