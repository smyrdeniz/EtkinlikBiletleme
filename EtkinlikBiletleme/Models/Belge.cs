namespace EtkinlikBiletleme.Models
{
    public class Belge
    {
        public int Id { get; set; }
        public string OrijinalDosyaAdi { get; set; } = string.Empty;
        public string KayitliDosyaAdi { get; set; } = string.Empty; // GUID tabanlı benzersiz ad
        public string DosyaYolu { get; set; } = string.Empty;
        public DateTime YuklenmeTarihi { get; set; } = DateTime.Now;

        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        public int BiletId { get; set; }
        public Bilet? Bilet { get; set; }
    }
}