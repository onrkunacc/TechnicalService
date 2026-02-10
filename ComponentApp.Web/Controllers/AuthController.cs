using ComponentApp.Services.Interfaces;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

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
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _kullaniciService.ValidateUser(model.Username, model.Password);
            if (user == null)
            {
                ViewBag.Message = "Geçersiz kullanıcı adı veya şifre";
                return View(model);
            }

            // ✅ FIX: Int olarak yaz (GetInt32 ile okunacak)
            HttpContext.Session.SetInt32("UserId", user.KullaniciId);

            // ✅ Projede bazı yerler KullaniciId okuyor olabilir: uyumluluk için set et
            HttpContext.Session.SetInt32("KullaniciId", user.KullaniciId);

            HttpContext.Session.SetString("KullaniciAdi", $"{user.Isim} {user.Soyisim}");
            HttpContext.Session.SetString("Rol", user.Rol?.RolAdi ?? "");

            return RedirectToAction("Index", "Dashboard");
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
