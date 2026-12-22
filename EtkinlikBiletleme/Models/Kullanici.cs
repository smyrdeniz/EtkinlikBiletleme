namespace EtkinlikBiletleme.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty; // SHA256 Hash olarak saklanır

        public int RolId { get; set; } = 2; // 1: Admin, 2: User
        public Rol? Rol { get; set; }

        public ICollection<Bilet>? Biletler { get; set; }
        public ICollection<Belge>? Belgeler { get; set; }
    }
}