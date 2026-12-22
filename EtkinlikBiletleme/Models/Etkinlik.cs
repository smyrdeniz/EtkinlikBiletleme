namespace EtkinlikBiletleme.Models
{
    public class Etkinlik
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public DateTime Tarih { get; set; }
        public decimal Fiyat { get; set; }
        public int Kapasite { get; set; }

        public int KategoriId { get; set; }
        public Kategori? Kategori { get; set; }

        public int MekanId { get; set; }
        public Mekan? Mekan { get; set; }

        public ICollection<Bilet>? Biletler { get; set; }

        // Soft Delete (Geçici Silme) Alanları
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}
