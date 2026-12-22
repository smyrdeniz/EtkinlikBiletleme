namespace EtkinlikBiletleme.Models
{
    public class Mekan
    {
        public int Id { get; set; }
        public string MekanAdi { get; set; } = string.Empty;
        public string Sehir { get; set; } = string.Empty;

        public ICollection<Etkinlik>? Etkinlikler { get; set; }
    }
}