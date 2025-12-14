using Microsoft.AspNetCore.Mvc;

namespace tp_TODO.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string user)
        {
            HttpContext.Session.SetString("user", user);
            return RedirectToAction("Index", "Todos");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
