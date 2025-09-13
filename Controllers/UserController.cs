using Microsoft.AspNetCore.Mvc;
using FP.Models;
using Microsoft.AspNetCore.Identity.Data;

namespace FP.Controllers
{
    public class UserController : Controller
    {
        MyContext db = new MyContext();
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register( User u)
        {
            var EmailExists = db.Users.Any(e => e.Email == u.Email); // Replace with actual email existence check
            if (EmailExists) {
                ModelState.AddModelError("Email", "This email is already registered.");
                return View(u);
            }

            if (ModelState.IsValid)
            {
                db.Users.Add(u);
                db.SaveChanges();
       
                return RedirectToAction("Login");
            }
           return View(u);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = db.Users.Any(u => u.Email == email && u.password == password);
            if (user && ModelState.IsValid)
            {
                return RedirectToAction("Products", "Product");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View();
            }

        }
    }
}
