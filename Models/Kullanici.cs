using System.ComponentModel.DataAnnotations;

namespace AfetYardımPlatformu.Models
{
    public class Kullanici
    {
      public int Id { get; set; }

        [Required]
        [StringLength(11)]
        public string TcNo { get; set; }

        [Required]
        public string Sifre { get; set; }

        [Required]
        [RegularExpression(@"^[A-Za-zÇçĞğİıÖöŞşÜü\s]+$", ErrorMessage = "Ad Soyad sadece harf ve boşluk içerebilir.")]
        public string AdSoyad { get; set; }

        [Required]
        public string Rol { get; set; } // "Gonullu" veya "Admin"

        public ICollection<Talep>? Talepler { get; set; }
        public ICollection<Gonullu>? GonulluBilgileri { get; set; }
    }
} 