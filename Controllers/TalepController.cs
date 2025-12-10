using Microsoft.AspNetCore.Mvc;
using AfetYardımPlatformu.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace AfetYardimPlatformu.Controllers
{
    public class TalepController : Controller
    {
        private readonly AfetDbContext _context;
        private readonly string _openAIApiKey;

        public TalepController(AfetDbContext context, IOptions<OpenAIOptions> options)
        {
            _context = context;
            _openAIApiKey = options.Value.ApiKey;
        }


       public IActionResult AdminIndex()
       {
            if (HttpContext.Session.GetString("Rol") != "Admin")
                return RedirectToAction("Login", "Account");

            var talepler = _context.Talepler
                .OrderByDescending(t => t.TalepTarihi)
                .ToList();

            ViewBag.ToplamKullanici = _context.Kullanicilar.Count();
            ViewBag.ToplamGonullu = _context.Gonulluler.Count();
            ViewBag.ToplamTalep = _context.Talepler.Count();
            ViewBag.AcilTalep = _context.Talepler.Count(t => t.Durum == "Yüksek");

             return View(talepler); 
        }


        // Admin için: Tüm son gelen talepleri listele
        public IActionResult Talepler()
        {
            if (HttpContext.Session.GetString("Rol") != "Admin")
                return RedirectToAction("Login", "Account");

            // Son tarihine göre son eklenen ilk olacak şekilde getir
            var talepler = _context.Talepler
                .Include(t => t.Kullanici)
                .OrderByDescending(t => t.TalepTarihi)
                .Take(10)
                .ToList();

            return View(talepler);
        }

        // GET: /Talep
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("KullaniciId") == null)
                return RedirectToAction("Login", "Account");

            var kullaniciId = int.Parse(HttpContext.Session.GetString("KullaniciId"));
            var talepler = _context.Talepler
                .Include(t => t.Kullanici)
                .Where(t => t.KullaniciId == kullaniciId)
                .ToList();

            return View(talepler);
        }

        // GET: /Talep/Create
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("KullaniciId") == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        // POST: /Talep/Create
        [HttpPost]
        public async Task<IActionResult> Create(Talep talep)
        {
            if (ModelState.IsValid)
            {
                var kullaniciId = HttpContext.Session.GetString("KullaniciId");
                if (kullaniciId != null)
                {
                    talep.KullaniciId = int.Parse(kullaniciId);
                    talep.TalepTarihi = DateTime.Now;

                    // 💡 Yapay Zeka ile önem derecesi alınıyor
                    talep.Durum = await GetOnemDerecesiFromAI(talep.Aciklama);

                    _context.Talepler.Add(talep);
                    _context.SaveChanges();
                    TempData["TalepMesaj"] = "Talep başarıyla oluşturuldu.";
                    return RedirectToAction("Index");
                }
                else
                {
                    return RedirectToAction("Login", "Account");
                }
            }

            return View(talep);
        }

        // GET: /Talep/YardimEt/{id}
        [HttpGet]
        public IActionResult YardimEt(int id)
        {
            var talep = _context.Talepler.FirstOrDefault(t => t.Id == id);
            if (talep == null) return NotFound();
            return View(talep);
        }

        // POST: /Talep/YardimEt/{id}
        [HttpPost]
        public IActionResult YardimEt(int id, string Konum, string Not)
        {
            // Burada gerçek bir kayıt işlemi yapılabilir 
            TempData["YardimMesaj"] = "Yardım talebini üstlendiniz. Yöneticiye bildirildi.";
            return RedirectToAction("Talepler", "Gonullu");
        }

        // YAPAY ZEKÂ İLE ÖNEM DERECESİ BELİRLEME
        private async Task<string> GetOnemDerecesiFromAI(string aciklama)
        {
            var prompt = $"Aşağıda bir yardım talebi açıklaması verilmektedir. Lütfen bu talebin önem derecesini sadece 'Düşük', 'Orta' veya 'Yüksek' olarak belirt:\n\nYardım Talebi Açıklaması:\n\"\"\"{aciklama}\"\"\"";

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_openAIApiKey}");

            var requestBody = new
            {
                model = "gpt-3.5-turbo",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                max_tokens = 10,
                temperature = 0
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);

            var responseString = await response.Content.ReadAsStringAsync();

            // Cevabı View'de görmek için geçici olarak gönder
            TempData["ApiCevabi"] = responseString;

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("OpenAI API hatası:\n" + responseString);
                return "Bilinmiyor";
            }

            try
            {
                using var doc = JsonDocument.Parse(responseString);
                string result = "";

                if (doc.RootElement.TryGetProperty("choices", out var choices) &&
                    choices[0].TryGetProperty("message", out var message) &&
                    message.TryGetProperty("content", out var contentJson))
                {
                    result = contentJson.GetString();
                }
                else if (choices[0].TryGetProperty("text", out var textJson))
                {
                    result = textJson.GetString();
                }
                else
                {
                    return "Bilinmiyor";
                }

                if (result.Contains("yüksek", StringComparison.OrdinalIgnoreCase)) return "Yüksek";
                if (result.Contains("orta", StringComparison.OrdinalIgnoreCase)) return "Orta";
                if (result.Contains("düşük", StringComparison.OrdinalIgnoreCase)) return "Düşük";

                return "Bilinmiyor";
            }
            catch (Exception ex)
            {
                Console.WriteLine("OpenAI yanıtı parse edilemedi: " + ex.Message);
                Console.WriteLine("Gelen yanıt:\n" + responseString);
                return "Bilinmiyor";
            }
        }
    }
}
