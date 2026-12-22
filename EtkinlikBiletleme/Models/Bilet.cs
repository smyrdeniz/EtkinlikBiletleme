namespace EtkinlikBiletleme.Models
{
    public class Bilet
    {
        public int Id { get; set; }
        public int EtkinlikId { get; set; }
        public Etkinlik? Etkinlik { get; set; }

        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        public int Adet { get; set; }
        public DateTime SatinAlmaTarihi { get; set; } = DateTime.Now;
        public bool IsIptal { get; set; } = false;

        // 1. ve 2. Hafta Ödevi: StatusLookup Bağlantısı (Varsayılan 1: Beklemede)
        public int StatusId { get; set; } = 1;
        public StatusLookup? Status { get; set; }

        // Onay sonrası yüklenen belgeler
        public ICollection<Belge>? Belgeler { get; set; }
    }
}