using GroceryGenie.ViewModels;
using GroceryGenie.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroceryGenie.Controllers
{
    public class ExpenditureController : Controller
    {
        private readonly GroceryGenieContext _context;

        public ExpenditureController(GroceryGenieContext context)
        {
            _context = context;
        }
        public IActionResult Monthly()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (userId == null) return RedirectToAction("Login", "Login");

            var expenditures = _context.ShoppingLists
                .Include(s => s.Product)
                .Where(s => s.UserId == int.Parse(userId))
                .GroupBy(s => new { Year = s.CreatedAt.Value.Year, Month = s.CreatedAt.Value.Month })
                .Select(g => new MonthlyExpenditureViewModel
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalAmount = (double)g.Sum(x => x.TotalPrice),
                    CategoryBreakdown = g
                        .GroupBy(x => x.Product.Category)
                        .Select(cg => new CategoryExpenditure
                        {
                            Category = cg.Key,
                            Amount = (double)cg.Sum(x => x.TotalPrice)
                        }).ToList()
                })
                  .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ToList();

            return View(expenditures);
        }
    }
}
