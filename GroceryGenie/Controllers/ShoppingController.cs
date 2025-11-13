using GroceryGenie.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroceryGenie.Controllers
{
    public class ShoppingController : Controller
    {

        private readonly GroceryGenieContext _context;
        private readonly GeminiService _geminiService;
        public ShoppingController(GroceryGenieContext context, GeminiService geminiService)
        {
            _context = context;
            _geminiService = geminiService; 
        }
        public async Task<IActionResult> ViewList()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Login");
            
            var list = _context.ShoppingLists
                .Include(s => s.Product)
                .Where(s => s.UserId == int.Parse(userId))
                .OrderByDescending(s => s.CreatedAt)
                .ToList();

            var calories = new Dictionary<int, string>();

            foreach (var item in list)
            {
                try
                {          
                    string fat = item.Product?.Fat?.ToString() ?? "0";
                    string protein = item.Product?.Protein?.ToString() ?? "0";
                    string amount = item.Product?.Amount?.ToString() ?? "0";


                    var calorieText = await _geminiService.GetCalorieEstimateAsync(fat, protein);

                    
                    if (double.TryParse(new string(calorieText.Where(c => char.IsDigit(c) || c == '.').ToArray()), out var calorie))
                    {
                        item.EstimatedCalories = calorie;
                    }
                    else
                    {
                        item.EstimatedCalories = 0;
                    }
                }
                catch
                {
                  
                    item.EstimatedCalories = 0;
                }
            }
            ViewBag.Calories = calories;
            return View(list);

        }

        [HttpPost]
        public IActionResult DeleteItem(int id)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Login");

            var item = _context.ShoppingLists.FirstOrDefault(s => s.Id == id && s.UserId == int.Parse(userId));
            if (item != null)
            {
                _context.ShoppingLists.Remove(item);
                _context.SaveChanges();
            }

            return RedirectToAction("ViewList");
        }

        [HttpPost]
        public IActionResult ClearList()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Login");

            var items = _context.ShoppingLists.Where(s => s.UserId == int.Parse(userId)).ToList();
            _context.ShoppingLists.RemoveRange(items);
            _context.SaveChanges();

            return RedirectToAction("ViewList");
        }

    }
}
