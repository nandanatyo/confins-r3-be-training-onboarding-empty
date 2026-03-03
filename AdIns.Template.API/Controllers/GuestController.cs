using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers
{
    public class GuestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
