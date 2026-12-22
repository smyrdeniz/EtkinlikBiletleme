namespace EtkinlikBiletleme.Models
{
    public class StatusLookup
    {
        public int Id { get; set; }
        public string StatusName { get; set; } = string.Empty; // Beklemede, İnceleniyor, Onaylandı, Reddedildi
        public string BadgeColor { get; set; } = "secondary";  // warning, info, success, danger
        public string? Description { get; set; }

        public ICollection<Bilet>? Biletler { get; set; }
    }
}