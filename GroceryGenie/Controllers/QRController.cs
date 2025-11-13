using GroceryGenie.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;


namespace GroceryGenie.Controllers
{
    public class QRController : Controller
    {
        private readonly GroceryGenieContext _context;

        public QRController(GroceryGenieContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Scan()
        {
            return View();  
        }

        [HttpPost]
        [Route("QR/Scan")]
        public IActionResult Scan([FromBody] BarcodeDto data)
        {

            if (data == null || string.IsNullOrEmpty(data.Barcode))
            {
                return BadRequest("Geçersiz veri");
            }


            var product = _context.Products.FirstOrDefault(p => p.Barcode == data.Barcode);
            if (product == null)
            {
                return RedirectToAction("Scan");
            }

            // BURASI ÖNEMLİ: Confirm GET metoduna yönlendir
            return RedirectToAction("Confirm", new { productId = product.Id });

        }

        [HttpPost]
        public async Task<IActionResult> AddByBarcode([FromBody] BarcodeRequest request)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (userId == null)
                return Unauthorized();

            // Barkoda göre ürün bul
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Barcode == request.Barcode);
            if (product == null)

                return RedirectToAction("Scan");

            // Barkodu (isterseniz başka bilgileri de) tek seferlik saklayın
            TempData["ScannedBarcode"] = request.Barcode;

            // Adet sorulacak ekrana yönlendir
            return RedirectToAction(nameof(Confirm), new { productId = product.Id });
        }

    // İstek modelini tanımla
    public class BarcodeRequest
        {
            public string Barcode { get; set; }
        }

        [HttpGet]
        public IActionResult Confirm(int productId)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
                return RedirectToAction("Scan");

            ViewBag.Barcode = TempData["ScannedBarcode"]?.ToString();

            return View(product); // Confirm.cshtml dosyasına model olarak gönderiliyor
        }

        [HttpPost]

        public IActionResult Confirm(int productId, int adet)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Login");

            var product = _context.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
                return RedirectToAction("Scan");

            double totalPrice = (product.Price ?? 0) * adet;
            double estimatedCalories = (product.Calories ?? 0) * (product.Amount ?? 0);

            var item = new ShoppingList
            {
                ProductId = product.Id,
                UserId = int.Parse(userId),
                Adet = adet,
                Amount = product.Amount,
                TotalPrice = totalPrice,
                EstimatedCalories = estimatedCalories,
                CreatedAt = DateTime.Now
            };

            _context.ShoppingLists.Add(item);
            _context.SaveChanges();

            return RedirectToAction("ViewList", "Shopping");
        }
    }
}
