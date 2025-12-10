using Microsoft.AspNetCore.Mvc;
using AfetYardımPlatformu.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace AfetYardımPlatformu.Controllers
{
    public class AccountController : Controller
    {
        private readonly AfetDbContext _context;

        public AccountController(AfetDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(string TcNo, string Sifre)
        {
            var kullanici = _context.Kullanicilar
                .FirstOrDefault(k => k.TcNo == TcNo && k.Sifre == Sifre);

            if (kullanici != null)
            {   
                HttpContext.Session.SetString("AdSoyad", kullanici.AdSoyad); 

                HttpContext.Session.SetString("KullaniciId", kullanici.Id.ToString());
                HttpContext.Session.SetString("Rol", kullanici.Rol);
                ViewBag.Hata = "Giriş başarılı, yönlendiriliyor...";
                // Rol bazlı yönlendirme
                switch (kullanici.Rol)
                {
                    case "Admin":
                        return RedirectToAction("Index", "Admin");
                    case "Gonullu":
                        return RedirectToAction("Talepler", "Gonullu");
                    case "Vatandas":
                        return RedirectToAction("Create", "Talep");

                    default:
                        ViewBag.Hata = "Geçersiz rol!";
                        return View();
                }
            }

            ViewBag.Hata = "TC veya şifre hatalı.Kontrol Ediniz!";
            return View();
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public IActionResult Register(Kullanici model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_context.Kullanicilar.Any(k => k.TcNo == model.TcNo))
            {
                ViewBag.Hata = "Bu TC Kimlik numarası zaten kayıtlı!";
                return View(model);
            }

            _context.Kullanicilar.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
