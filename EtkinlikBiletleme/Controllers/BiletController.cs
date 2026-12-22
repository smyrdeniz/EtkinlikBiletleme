using EtkinlikBiletleme.Data;
using EtkinlikBiletleme.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EtkinlikBiletleme.Controllers
{
    public class BiletController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public BiletController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 1. Etkinlik Vitrini (Yalnızca IsDeleted == false olan aktif kayıtlar)
        public async Task<IActionResult> Index(
            string? arama,
            int? kategoriId,
            int? mekanId,
            decimal? minFiyat,
            decimal? maxFiyat,
            string? durumFiltresi)
        {
            var sorgu = _context.Etkinlikler
                .Where(e => !e.IsDeleted)
                .Include(e => e.Kategori)
                .Include(e => e.Mekan)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                sorgu = sorgu.Where(e => e.Ad.Contains(arama) ||
                                         e.Kategori!.KategoriAdi.Contains(arama) ||
                                         e.Mekan!.MekanAdi.Contains(arama));
            }

            if (kategoriId.HasValue && kategoriId.Value > 0)
            {
                sorgu = sorgu.Where(e => e.KategoriId == kategoriId.Value);
            }

            if (mekanId.HasValue && mekanId.Value > 0)
            {
                sorgu = sorgu.Where(e => e.MekanId == mekanId.Value);
            }

            if (minFiyat.HasValue)
            {
                sorgu = sorgu.Where(e => e.Fiyat >= minFiyat.Value);
            }

            if (maxFiyat.HasValue)
            {
                sorgu = sorgu.Where(e => e.Fiyat <= maxFiyat.Value);
            }

            if (durumFiltresi == "aktif")
            {
                sorgu = sorgu.Where(e => e.Tarih >= DateTime.Now);
            }
            else if (durumFiltresi == "gecmis")
            {
                sorgu = sorgu.Where(e => e.Tarih < DateTime.Now);
            }

            var etkinlikler = await sorgu.OrderBy(e => e.Tarih).ToListAsync();

            var satilanBiletler = await _context.Biletler
                .Where(b => !b.IsIptal)
                .GroupBy(b => b.EtkinlikId)
                .ToDictionaryAsync(g => g.Key, g => g.Sum(b => b.Adet));

            ViewBag.Kategoriler = await _context.Kategoriler.Where(k => k.AktifMi).ToListAsync();
            ViewBag.Mekanlar = await _context.Mekanlar.ToListAsync();
            ViewBag.SatilanBiletler = satilanBiletler;

            ViewBag.Arama = arama;
            ViewBag.SeciliKategoriId = kategoriId;
            ViewBag.SeciliMekanId = mekanId;
            ViewBag.MinFiyat = minFiyat;
            ViewBag.MaxFiyat = maxFiyat;
            ViewBag.DurumFiltresi = durumFiltresi;

            return View(etkinlikler);
        }

        // 2. Bilet Satın Alma Sayfası (Silinmiş etkinlik URL ile açılırsa NotFound döner)
        [Authorize]
        public async Task<IActionResult> Satis(int? id)
        {
            if (id == null) return NotFound();

            var etkinlik = await _context.Etkinlikler
                .Include(e => e.Kategori)
                .Include(e => e.Mekan)
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

            if (etkinlik == null) return NotFound();

            int satilan = await _context.Biletler
                .Where(b => b.EtkinlikId == id && !b.IsIptal)
                .SumAsync(b => b.Adet);

            ViewBag.Etkinlik = etkinlik;
            ViewBag.KalanKapasite = etkinlik.Kapasite - satilan;
            return View();
        }

        // 3. Bilet Satın Alma İşlemi (POST)
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Satis(int etkinlikId, int adet)
        {
            var etkinlik = await _context.Etkinlikler
                .Include(e => e.Kategori)
                .Include(e => e.Mekan)
                .FirstOrDefaultAsync(e => e.Id == etkinlikId && !e.IsDeleted);

            if (etkinlik == null) return NotFound();

            int mevcutSatilan = await _context.Biletler
                .Where(b => b.EtkinlikId == etkinlikId && !b.IsIptal)
                .SumAsync(b => b.Adet);

            if (mevcutSatilan + adet > etkinlik.Kapasite)
            {
                ModelState.AddModelError("", $"Mekan kapasitesi yetersiz! Kalan bilet sayısı: {etkinlik.Kapasite - mevcutSatilan}");
                ViewBag.Etkinlik = etkinlik;
                ViewBag.KalanKapasite = etkinlik.Kapasite - mevcutSatilan;
                return View();
            }

            int kullaniciId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var bilet = new Bilet
            {
                EtkinlikId = etkinlikId,
                KullaniciId = kullaniciId,
                Adet = adet,
                SatinAlmaTarihi = DateTime.Now,
                IsIptal = false,
                StatusId = 1
            };

            _context.Biletler.Add(bilet);
            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Bilet talebiniz alındı ve 'Beklemede' durumuna eklendi. Yönetici onayından sonra belge yükleyebilirsiniz.";
            return RedirectToAction("Biletlerim");
        }

        // 4. Kullanıcının Biletlerini ve Belgelerini Listeleme
        [Authorize]
        public async Task<IActionResult> Biletlerim()
        {
            int kullaniciId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var biletler = await _context.Biletler
                .Include(b => b.Etkinlik).ThenInclude(e => e!.Mekan)
                .Include(b => b.Status)
                .Include(b => b.Belgeler)
                .Where(b => b.KullaniciId == kullaniciId)
                .OrderByDescending(b => b.SatinAlmaTarihi)
                .ToListAsync();

            return View(biletler);
        }

        // 5. Yönetici Onayı Sonrası Belge Yükleme
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BelgeYukle(int biletId, IFormFile dosya)
        {
            int kullaniciId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var bilet = await _context.Biletler
                .FirstOrDefaultAsync(b => b.Id == biletId && b.KullaniciId == kullaniciId);

            if (bilet == null || bilet.StatusId != 3 || bilet.IsIptal)
            {
                TempData["Hata"] = "Yetkisiz işlem! Yalnızca yönetici tarafından ONAYLANMIŞ kayıtlar için belge yükleyebilirsiniz.";
                return RedirectToAction("Biletlerim");
            }

            if (dosya == null || dosya.Length == 0)
            {
                TempData["Hata"] = "Lütfen yüklenecek bir dosya seçiniz.";
                return RedirectToAction("Biletlerim");
            }

            if (dosya.Length > 5 * 1024 * 1024)
            {
                TempData["Hata"] = "Dosya boyutu maksimum 5 MB olabilir.";
                return RedirectToAction("Biletlerim");
            }

            var izinliUzantilar = new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".png" };
            var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
            if (!izinliUzantilar.Contains(uzanti))
            {
                TempData["Hata"] = "Geçersiz dosya formatı! Sadece .pdf, .docx, .xlsx, .jpg ve .png yüklenebilir.";
                return RedirectToAction("Biletlerim");
            }

            string klasorYolu = Path.Combine(_env.WebRootPath, "Uploads", "Documents");
            if (!Directory.Exists(klasorYolu))
                Directory.CreateDirectory(klasorYolu);

            string guidDosyaAdi = $"{Guid.NewGuid()}{uzanti}";
            string tamDosyaYolu = Path.Combine(klasorYolu, guidDosyaAdi);

            using (var stream = new FileStream(tamDosyaYolu, FileMode.Create))
            {
                await dosya.CopyToAsync(stream);
            }

            var yeniBelge = new Belge
            {
                OrijinalDosyaAdi = dosya.FileName,
                KayitliDosyaAdi = guidDosyaAdi,
                DosyaYolu = $"/Uploads/Documents/{guidDosyaAdi}",
                YuklenmeTarihi = DateTime.Now,
                KullaniciId = kullaniciId,
                BiletId = bilet.Id
            };

            _context.Belgeler.Add(yeniBelge);
            await _context.SaveChangesAsync();

            TempData["Mesaj"] = $"'{dosya.FileName}' belgesi başarıyla yüklendi.";
            return RedirectToAction("Biletlerim");
        }

        // 6. Bilet İptal Etme
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IptalEt(int biletId)
        {
            int kullaniciId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var bilet = await _context.Biletler.FirstOrDefaultAsync(b => b.Id == biletId && b.KullaniciId == kullaniciId);

            if (bilet == null) return NotFound();

            bilet.IsIptal = true;
            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Biletiniz iptal edildi.";
            return RedirectToAction("Biletlerim");
        }
    }
}
