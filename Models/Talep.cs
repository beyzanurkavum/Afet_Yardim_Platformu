using System.ComponentModel.DataAnnotations;
namespace AfetYardımPlatformu.Models
{
    public class Talep
    { public int Id { get; set; }

        [Required]
        public int KullaniciId { get; set; }

        [Required(ErrorMessage = "Konum boş geçilemez.")]
        public string Konum { get; set; }

        [Required(ErrorMessage = "Açıklama boş geçilemez.")]
        public string? Aciklama { get; set; }

        public DateTime TalepTarihi { get; set; } = DateTime.Now;

        public string? Durum { get; set; } // "Acil", "Orta", "Düşük"

        // Navigation
        public Kullanici? Kullanici { get; set; }
    }
} 