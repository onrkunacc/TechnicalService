using ComponentApp.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Web.Controllers
{
    [RoleCheck("admin")]
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
