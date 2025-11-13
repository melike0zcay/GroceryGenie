using GroceryGenie.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GroceryGenie.Controllers
{
    public class RegisterController : Controller
    {

        private readonly GroceryGenieContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public RegisterController(GroceryGenieContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string username, string email, string password)
        {
            var userExist = _context.Users
                .Any(u => u.Username == username || u.Email == email);

            if (userExist)
            {
                ViewBag.Error = "Bu kullanıcı adı veya e-posta zaten kullanılıyor.";
                return View();           
            }

            var newUser = new User
            {
                Username = username,
                Email = email,
            };

            newUser.PasswordHash = _passwordHasher.HashPassword(newUser, password);

            _context.Users.Add(newUser);
            _context.SaveChanges();

            //HttpContext.Session.SetString("UserId",newUser.Id.ToString());

            return RedirectToAction("Login", "Login");
        }
    }
}
