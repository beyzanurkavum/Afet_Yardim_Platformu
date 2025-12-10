using Microsoft.AspNetCore.Mvc;
using AfetYardımPlatformu.Models;
using Microsoft.EntityFrameworkCore;


namespace AfetYardımPlatformu.Controllers
{
    public class AdminController : Controller
    {
        private readonly AfetDbContext _context;

        public AdminController(AfetDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Dashboard verileri
            ViewBag.ToplamKullanici = _context.Kullanicilar.Count();
            ViewBag.ToplamGonullu = _context.Gonulluler.Count();
            ViewBag.ToplamTalep = _context.Talepler.Count();
            ViewBag.AcilTalep = _context.Talepler.Count(t => t.Durum == "Yüksek");

            ViewBag.SonTalepler = _context.Talepler
                .OrderByDescending(t => t.TalepTarihi)
                .Take(5)
                .ToList();

            return View();
        }
        public IActionResult AdminIndex()
        {
            var talepler = _context.Talepler
                .Include(t => t.Kullanici)
                .OrderByDescending(t => t.TalepTarihi)
                .ToList();

            ViewBag.TalepKoordinatlar = talepler
                .Where(t => !string.IsNullOrEmpty(t.Konum) && t.Konum.Contains(","))
                .Select(t =>
                {
                    var k = t.Konum.Split(',');
                    return new {
                        adSoyad = t.Kullanici?.AdSoyad ?? "Bilinmiyor",
                        aciklama = t.Aciklama,
                        durum = t.Durum,
                        lat = k[0].Trim(),
                        lng = k[1].Trim()
                    };
                }).ToList();
            ViewBag.TalepKoordinatlarJson = System.Text.Json.JsonSerializer.Serialize(ViewBag.TalepKoordinatlar);
            return View(); 
        }
        public IActionResult Kullanicilar()
        {
            var kullanicilar = _context.Kullanicilar.ToList();
            return View(kullanicilar);
        }
        public IActionResult Talepler()
        {
            var talepler = _context.Talepler
                .Include(t => t.Kullanici)
                .OrderByDescending(t => t.TalepTarihi)
                .ToList();

            var yardimlar = _context.Yardimlar.ToList();
            var gonulluler = _context.Gonulluler.ToList();
            var kullanicilar = _context.Kullanicilar.ToList();

            // Taleplerle birlikte yardım eden gönüllü ve kullanıcıyı eşleştir
            var talepViewModels = talepler.Select(t => {
                var yardim = yardimlar.FirstOrDefault(y => y.TalepId == t.Id);
                Gonullu yardimEdenGonullu = null;
                Kullanici yardimEdenKullanici = null;
                if (yardim != null)
                {
                    yardimEdenGonullu = gonulluler.FirstOrDefault(g => g.Id == yardim.GonulluId);
                    if (yardimEdenGonullu != null)
                        yardimEdenKullanici = kullanicilar.FirstOrDefault(k => k.Id == yardimEdenGonullu.KullaniciId);
                }
                return new {
                    Talep = t,
                    Yardim = yardim,
                    YardimEdenGonullu = yardimEdenGonullu,
                    YardimEdenKullanici = yardimEdenKullanici
                };
            }).ToList();

            return View(talepViewModels);
        }
    }
}
