using Microsoft.AspNetCore.Mvc;
using AfetYardımPlatformu.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AfetYardimPlatformu.Controllers
{
    public class GonulluController : Controller
    {
        private readonly AfetDbContext _context;

        public GonulluController(AfetDbContext context)
        {
            _context = context;
        }

        // GET: /Gonullu
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("KullaniciId") == null)
               return RedirectToAction("Login", "Account");
            var gonulluler = _context.Gonulluler.ToList();
            return View(gonulluler);
        }
        // GET: Gonullu/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Gonullu/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Gonullu gonullu)
        {
            if (ModelState.IsValid)
            {
                _context.Gonulluler.Add(gonullu);
                _context.SaveChanges();
                 return RedirectToAction("Index");
            }
             return View(gonullu);
        }
        // Gönüllülerin yardım taleplerini görebileceği sayfa
        public IActionResult Talepler()
        {
            var talepler = _context.Talepler.ToList();
            var yardimEdilenTalepIdler = _context.Yardimlar.Select(y => y.TalepId).ToList();
            ViewBag.YardimEdilenTalepIdler = yardimEdilenTalepIdler;
            var kullaniciIdStr = HttpContext.Session.GetString("KullaniciId");
            if (!string.IsNullOrEmpty(kullaniciIdStr))
            {
                int kullaniciId = int.Parse(kullaniciIdStr);
                var kullanici = _context.Kullanicilar.FirstOrDefault(k => k.Id == kullaniciId);
                ViewBag.KullaniciAd = kullanici != null ? kullanici.AdSoyad : "";
            }
            return View(talepler);
        }

        // Gönüllünün kendi bilgilerini görebileceği ve güncelleyebileceği sayfa
        [HttpGet]
        public IActionResult Bilgilerim()
        {
            var tc = HttpContext.Session.GetString("KullaniciId");
            if (string.IsNullOrEmpty(tc)) return RedirectToAction("Login", "Account");
            var kullaniciId = int.Parse(tc);
            var kullanici = _context.Kullanicilar.FirstOrDefault(k => k.Id == kullaniciId);
            Gonullu gonullu = null;
            if (kullanici != null)
                gonullu = _context.Gonulluler.FirstOrDefault(g => g.TcKimlikNo == kullanici.TcNo);
            if (gonullu == null)
                gonullu = new Gonullu();
            return View(gonullu);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Bilgilerim(Gonullu model, string islemTipi)
        {
            var tc = HttpContext.Session.GetString("KullaniciId");
            if (string.IsNullOrEmpty(tc)) return RedirectToAction("Login", "Account");
            var kullaniciId = int.Parse(tc);
            var kullanici = _context.Kullanicilar.FirstOrDefault(k => k.Id == kullaniciId);
            if (kullanici == null) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                if (islemTipi == "Kaydet" && model.Id == 0)
                {
                    model.TcKimlikNo = kullanici.TcNo;
                    model.KullaniciId = kullanici.Id;
                    _context.Gonulluler.Add(model);
                    _context.SaveChanges();
                    ViewBag.Mesaj = "Bilgileriniz kaydedildi.";
                }
                else if (islemTipi == "Güncelle" && model.Id != 0)
                {
                    var mevcut = _context.Gonulluler.FirstOrDefault(g => g.Id == model.Id && g.TcKimlikNo == kullanici.TcNo);
                    if (mevcut != null)
                    {
                        mevcut.AdSoyad = model.AdSoyad;
                        mevcut.TcKimlikNo = kullanici.TcNo;
                        mevcut.DogumTarihi = model.DogumTarihi;
                        mevcut.Telefon = model.Telefon;
                        mevcut.Email = model.Email;
                        mevcut.Sehir = model.Sehir;
                        mevcut.Ilce = model.Ilce;
                        mevcut.Adres = model.Adres;
                        mevcut.Yetkinlikler = model.Yetkinlikler;
                        mevcut.Deneyim = model.Deneyim;
                        mevcut.Aciklama = model.Aciklama;
                        mevcut.MusaitGunler = model.MusaitGunler;
                        mevcut.MusaitSaat = model.MusaitSaat;
                        _context.SaveChanges();
                        ViewBag.Mesaj = "Bilgileriniz güncellendi.";
                    }
                }
            }
            // En güncel veriyi tekrar çekip gönder
            var gonullu = _context.Gonulluler.FirstOrDefault(g => g.TcKimlikNo == kullanici.TcNo);
            if (gonullu == null)
                gonullu = new Gonullu();
            return View(gonullu);
        }
    }
}
