using Microsoft.AspNetCore.Mvc;

namespace Digsybot_backend.Controllers
{
    public class DataFetchController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
