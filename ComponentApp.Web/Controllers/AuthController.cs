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
                    // Kullanıcı bilgilerini session'a kaydediyoruz.
                    HttpContext.Session.SetString("UserId", user.KullaniciId.ToString());
                    HttpContext.Session.SetString("FullName", user.KullaniciAdi);

                    // Konsola yazdırarak kontrol ediyoruz
                    Console.WriteLine($"Session UserId: {HttpContext.Session.GetString("UserId")}");
                    Console.WriteLine($"Session FullName: {HttpContext.Session.GetString("FullName")}");

                    return RedirectToAction("Index", "Home");  // Giriş başarılıysa Anasayfaya yönlendirme
                }
                ViewBag.Message = "Geçersiz kullanıcı adı veya şifre";
            }
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();  // Oturum kapatıldığında session temizleniyor
            return RedirectToAction("Login");
        }
    }
}
