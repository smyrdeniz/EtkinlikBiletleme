using EtkinlikBiletleme.Data;
using EtkinlikBiletleme.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EtkinlikBiletleme.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                ToplamEtkinlikSayisi = await _context.Etkinlikler.CountAsync(e => !e.IsDeleted),
                AktifEtkinlikSayisi = await _context.Etkinlikler.CountAsync(e => !e.IsDeleted && e.Tarih >= DateTime.Now),
                KategoriSayisi = await _context.Kategoriler.CountAsync(k => k.AktifMi),
                MekanSayisi = await _context.Mekanlar.CountAsync(),
                ToplamSatilanBiletAdedi = await _context.Biletler
                    .Where(b => !b.IsIptal)
                    .SumAsync(b => (int?)b.Adet) ?? 0,
                OnayBekleyenTalepSayisi = await _context.Biletler
                    .CountAsync(b => !b.IsIptal && b.StatusId == 1),
                SonEklenenEtkinlikler = await _context.Etkinlikler
                    .Where(e => !e.IsDeleted)
                    .Include(e => e.Kategori)
                    .Include(e => e.Mekan)
                    .OrderByDescending(e => e.Id)
                    .Take(5)
                    .ToListAsync()
            };

            return View(model);
        }
    }
}
