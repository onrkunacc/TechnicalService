using ComponentApp.Services.Interfaces;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ComponentApp.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IKullaniciService _kullaniciService;

        public AuthController(IKullaniciService kullaniciService)
        {
            _kullaniciService = kullaniciService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _kullaniciService.ValidateUser(model.Username, model.Password);
                if (user != null)
                {
                    HttpContext.Session.SetString("UserId", user.KullaniciId.ToString());
                    HttpContext.Session.SetString("KullaniciAdi", $"{user.Isim} {user.Soyisim}");
                    HttpContext.Session.SetString("Rol", user.Rol?.RolAdi ?? "");

                    return RedirectToAction("Index", "Home");
                }
                ViewBag.Message = "Geçersiz kullanıcı adı veya şifre";
            }
            return View(model);
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); 
            return RedirectToAction("Login");
        }
    }
}
