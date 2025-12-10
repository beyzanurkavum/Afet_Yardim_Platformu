using System;

namespace AfetYardımPlatformu.Models
{
    public class Yardim
    {
        public int Id { get; set; }
        public int TalepId { get; set; }
        public int GonulluId { get; set; }
        public string Konum { get; set; }
        public string Not { get; set; }
        public DateTime Tarih { get; set; }
    }
} 