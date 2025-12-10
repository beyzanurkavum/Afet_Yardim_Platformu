using Microsoft.AspNetCore.Mvc;
//using AfetYardımPlatformu.Data;
using Microsoft.EntityFrameworkCore;
  using AfetYardımPlatformu.Models;

namespace AfetYardimPlatformu.Controllers
{
    public class HaritaController : Controller
    {
        private readonly AfetDbContext _context;

        public HaritaController(AfetDbContext context)
        {
            _context = context;
        }

        // Harita Sayfası
        public IActionResult Index()
        {
            return View();
        }

        // JSON ile talepleri döner
        [HttpGet]
        public IActionResult GetTalepler()
        {
            var talepler = _context.Talepler
                .Select(t => new {
                    Konum = t.Konum,
                    Aciklama = t.Aciklama,
                    Durum = t.Durum
                }).ToList();

            return Json(talepler);
        }
    }
}
