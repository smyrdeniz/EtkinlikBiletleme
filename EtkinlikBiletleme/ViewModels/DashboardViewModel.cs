using EtkinlikBiletleme.Models;

namespace EtkinlikBiletleme.ViewModels
{
    public class DashboardViewModel
    {
        public int ToplamEtkinlikSayisi { get; set; }
        public int AktifEtkinlikSayisi { get; set; }
        public int KategoriSayisi { get; set; }
        public int MekanSayisi { get; set; }
        public int ToplamSatilanBiletAdedi { get; set; }
        public int OnayBekleyenTalepSayisi { get; set; }
        public List<Etkinlik> SonEklenenEtkinlikler { get; set; } = new();
    }
}
