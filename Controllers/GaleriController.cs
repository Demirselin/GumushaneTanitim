using Microsoft.AspNetCore.Mvc;

namespace GumushaneTanitim.Controllers
{
    public class GaleriController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
