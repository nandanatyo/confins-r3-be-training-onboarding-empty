using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers
{
    public class ReservationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
