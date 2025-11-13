using GroceryGenie.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GroceryGenie.Controllers
{
    public class LoginController : Controller
    {
        private readonly GroceryGenieContext _context;
        private readonly PasswordHasher<User> _passwordHasher;
        public LoginController(GroceryGenieContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }


        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username,string password)
        {
            try
            {
                var user = _context.Users
               .FirstOrDefault(u => u.Username == username);
                if (user == null)
                {
                    ViewBag.Error = "Kullanıcı bulunamadı.";
                    return View();
                }

                var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
                if (result == PasswordVerificationResult.Success)
                {
                    HttpContext.Session.SetString("UserId", user.Id.ToString());
                    HttpContext.Session.SetString("IsAdmin", user.IsAdmin.ToString());
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Error = "Şifre yanlış.";
                    return View();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.ToString();
                return Json(ex.ToString());
            }
           
        }

        private bool IsAdmin()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            return isAdmin != null && bool.TryParse(isAdmin, out var result) && result;
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // 🔐 Oturumu temizle
            return RedirectToAction("Login", "Login"); // 🔁 Login sayfasına yönlendir
        }

    }
}
