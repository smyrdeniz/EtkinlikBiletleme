namespace EtkinlikBiletleme.Models
{
    public class Kategori
    {
        public int Id { get; set; }
        public string KategoriAdi { get; set; } = string.Empty;
        public bool AktifMi { get; set; } = true;

        public ICollection<Etkinlik>? Etkinlikler { get; set; }
    }
}