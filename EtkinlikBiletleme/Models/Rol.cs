namespace EtkinlikBiletleme.Models
{
    public class Rol
    {
        public int Id { get; set; }
        public string RolAdi { get; set; } = string.Empty;

        public ICollection<Kullanici>? Kullanicilar { get; set; }
    }
}