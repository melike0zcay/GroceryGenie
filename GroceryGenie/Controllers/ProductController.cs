using System.Windows.Markup;
using GroceryGenie.Models;
using Microsoft.AspNetCore.Mvc;
using QRCoder;
using System.Drawing;
using System.IO;
namespace GroceryGenie.Controllers
{
    public class ProductController : Controller
    {
        private readonly GroceryGenieContext _context;

        public ProductController(GroceryGenieContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Add()
        {
            if (!IsAdmin()) return RedirectToAction("Unauthorized", "Home");
            return View();  
        }

        [HttpPost]
        public IActionResult Add(Product product)
        {
            if (!IsAdmin()) return RedirectToAction("Unauthorized", "Home");

            var userId = HttpContext.Session.GetString("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Login");
            }

            product.UserId = int.Parse(userId);
            product.CreatedAt = DateTime.Now;


            _context.Products.Add(product);
            _context.SaveChanges();

            ViewBag.Message = "Ürün başarıyla eklendi!";
            return View();
        }

        public IActionResult List()
        {
            if (!IsAdmin()) return RedirectToAction("Unauthorized", "Home");

            var userId = HttpContext.Session.GetString("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Login");

            var products = _context.Products
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            return View(products);
        }

        public IActionResult Delete(int id)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Login");
            }

            var product = _context.Products.FirstOrDefault(p => p.Id == id && p.UserId == int.Parse(userId));
            if(product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
                ViewBag.Message = "Ürün başarıyla silindi!";
            }
            else
            {
                ViewBag.Message = "Ürün bulunamadı!";
            }

            return RedirectToAction("List");
        }

        [HttpGet("Update")]
        public IActionResult Update(int id)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Login");
            }
            var product = _context.Products.FirstOrDefault(p => p.Id == id && p.UserId == int.Parse(userId));
            if (product == null)
            {
                return RedirectToAction("List");
            }

            return View(product);
        }

        [HttpPost("Update")]
        public IActionResult Update(int id,string name,double calories,double fat,double protein,double price,string barcode)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Login");
            }
            var product = _context.Products.FirstOrDefault(p => p.Id == id && p.UserId == int.Parse(userId));
            if (product == null)
            {
                return RedirectToAction("List");
            }
            else
            {
                product.Name = name;
                product.Fat = fat;
                product.Protein = protein;
                product.Price = price;
                product.Barcode = barcode;
                product.UpdatedDate = DateTime.Now;

                _context.SaveChanges();

                TempData["Message"] = "Product updated successfully!";
                return RedirectToAction("List");
            }
        }

        private bool IsAdmin()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            return isAdmin != null && bool.TryParse(isAdmin, out var result) && result;
        }


    }
}
