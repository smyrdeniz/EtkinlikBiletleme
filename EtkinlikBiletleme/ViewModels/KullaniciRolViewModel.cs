namespace EtkinlikBiletleme.ViewModels
{
    public class KullaniciRolViewModel
    {
        public int KullaniciId { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int MevcutRolId { get; set; }
        public string MevcutRolAdi { get; set; } = string.Empty;
    }
}