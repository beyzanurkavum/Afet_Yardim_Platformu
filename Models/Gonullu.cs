using System;
using System.ComponentModel.DataAnnotations;

namespace AfetYardımPlatformu.Models
{
    public class Gonullu
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur")]
        public string AdSoyad { get; set; }

        [Required(ErrorMessage = "TC Kimlik No zorunludur")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "TC Kimlik No 11 haneli olmalı")]
        public string TcKimlikNo { get; set; }

        [Required(ErrorMessage = "Doğum tarihi zorunludur")]
        public DateTime DogumTarihi { get; set; }

        [Required(ErrorMessage = "Telefon zorunludur")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası girin")]
        public string Telefon { get; set; }

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin")]
        public string Email { get; set; }

        public string Sehir { get; set; }
        public string Ilce { get; set; }
        public string Konum { get; set; }
        public string Adres { get; set; }
        public string Yetkinlikler { get; set; } // checkboxlar virgülle ayrılacak
        public bool Deneyim { get; set; } // daha önce gönüllü oldu mu
        public string Aciklama { get; set; }
        public string MusaitGunler { get; set; } // Pazartesi,Salı,...
        public string MusaitSaat { get; set; } // 09:00-18:00 gibi
    }
} 