using Microsoft.AspNetCore.Mvc;

namespace tp_TODO.Controllers
{
    public class ThemeController : Controller
    {

        [Route("/switch-theme")]
        public IActionResult Switch()

        {

            if (Request.Cookies["theme"] == "dark")
            {
                Response.Cookies.Append("theme", "light");
            }
            else if (Request.Cookies["theme"] == "light")
            {
                Response.Cookies.Append("theme", "dark");
            }
            else
            {
                Response.Cookies.Append("theme", "light");
            }
            return RedirectToAction("List", "todo");
        }
    }
}