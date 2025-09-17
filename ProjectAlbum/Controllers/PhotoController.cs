using Microsoft.AspNetCore.Mvc;

namespace ProjectAlbum.Controllers
{
    public class PhotoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
