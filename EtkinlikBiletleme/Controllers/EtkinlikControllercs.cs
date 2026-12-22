using ClosedXML.Excel;
using EtkinlikBiletleme.Data;
using EtkinlikBiletleme.Models;
using EtkinlikBiletleme.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Security.Claims;

namespace EtkinlikBiletleme.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EtkinlikController : Controller
    {
        private readonly AppDbContext _context;
        public EtkinlikController(AppDbContext context) => _context = context;

        // 1. Etkinlik Listesi (Yalnızca IsDeleted == false olan aktif kayıtlar)
        public async Task<IActionResult> Index(
            string? arama,
            int? kategoriId,
            int? mekanId,
            DateTime? baslangicTarihi,
            DateTime? bitisTarihi)
        {
            var sorgu = _context.Etkinlikler
                .Where(e => !e.IsDeleted)
                .Include(e => e.Kategori)
                .Include(e => e.Mekan)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
                sorgu = sorgu.Where(e => e.Ad.Contains(arama));

            if (kategoriId.HasValue && kategoriId.Value > 0)
                sorgu = sorgu.Where(e => e.KategoriId == kategoriId.Value);

            if (mekanId.HasValue && mekanId.Value > 0)
                sorgu = sorgu.Where(e => e.MekanId == mekanId.Value);

            if (baslangicTarihi.HasValue)
                sorgu = sorgu.Where(e => e.Tarih >= baslangicTarihi.Value);

            if (bitisTarihi.HasValue)
                sorgu = sorgu.Where(e => e.Tarih <= bitisTarihi.Value.AddDays(1));

            ViewBag.Kategoriler = await _context.Kategoriler.ToListAsync();
            ViewBag.Mekanlar = await _context.Mekanlar.ToListAsync();
            ViewBag.Arama = arama;
            ViewBag.SeciliKategoriId = kategoriId;
            ViewBag.SeciliMekanId = mekanId;
            ViewBag.BaslangicTarihi = baslangicTarihi?.ToString("yyyy-MM-dd");
            ViewBag.BitisTarihi = bitisTarihi?.ToString("yyyy-MM-dd");

            var etkinlikler = await sorgu.OrderByDescending(e => e.Id).ToListAsync();
            return View(etkinlikler);
        }

        // 2. Yeni Etkinlik Ekleme
        public IActionResult Create()
        {
            ViewBag.Kategoriler = new SelectList(_context.Kategoriler.Where(k => k.AktifMi), "Id", "KategoriAdi");
            ViewBag.Mekanlar = new SelectList(_context.Mekanlar, "Id", "MekanAdi");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Etkinlik etkinlik)
        {
            if (ModelState.IsValid)
            {
                etkinlik.IsDeleted = false;
                etkinlik.DeletedAt = null;
                _context.Etkinlikler.Add(etkinlik);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Etkinlik başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Kategoriler = new SelectList(_context.Kategoriler, "Id", "KategoriAdi", etkinlik.KategoriId);
            ViewBag.Mekanlar = new SelectList(_context.Mekanlar, "Id", "MekanAdi", etkinlik.MekanId);
            return View(etkinlik);
        }

        // 3. Etkinlik Düzenleme (Silinmiş kayıtlara URL ile erişimi engeller -> NotFound)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var etkinlik = await _context.Etkinlikler
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
            if (etkinlik == null) return NotFound();

            ViewBag.Kategoriler = new SelectList(_context.Kategoriler, "Id", "KategoriAdi", etkinlik.KategoriId);
            ViewBag.Mekanlar = new SelectList(_context.Mekanlar, "Id", "MekanAdi", etkinlik.MekanId);
            return View(etkinlik);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Etkinlik etkinlik)
        {
            if (id != etkinlik.Id) return NotFound();

            var mevcutEtkinlik = await _context.Etkinlikler
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
            if (mevcutEtkinlik == null) return NotFound();

            if (ModelState.IsValid)
            {
                mevcutEtkinlik.Ad = etkinlik.Ad;
                mevcutEtkinlik.Tarih = etkinlik.Tarih;
                mevcutEtkinlik.Fiyat = etkinlik.Fiyat;
                mevcutEtkinlik.Kapasite = etkinlik.Kapasite;
                mevcutEtkinlik.KategoriId = etkinlik.KategoriId;
                mevcutEtkinlik.MekanId = etkinlik.MekanId;

                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Etkinlik başarıyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Kategoriler = new SelectList(_context.Kategoriler, "Id", "KategoriAdi", etkinlik.KategoriId);
            ViewBag.Mekanlar = new SelectList(_context.Mekanlar, "Id", "MekanAdi", etkinlik.MekanId);
            return View(etkinlik);
        }

        // 4. Etkinlik Silme (SOFT DELETE: Fiziksel silme yerine IsDeleted = true)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var etkinlik = await _context.Etkinlikler.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
            if (etkinlik != null)
            {
                etkinlik.IsDeleted = true;
                etkinlik.DeletedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = $"'{etkinlik.Ad}' etkinliği geçici olarak silindi ve Çöp Kutusu'na taşındı.";
            }
            return RedirectToAction(nameof(Index));
        }

        // 4.1. Silinen Kayıtlar / Çöp Kutusu (IsDeleted == true)
        public async Task<IActionResult> Silinenler()
        {
            var silinenEtkinlikler = await _context.Etkinlikler
                .Where(e => e.IsDeleted)
                .Include(e => e.Kategori)
                .Include(e => e.Mekan)
                .OrderByDescending(e => e.DeletedAt)
                .ToListAsync();

            return View(silinenEtkinlikler);
        }

        // 4.2. Silinen Kaydı Geri Yükleme (RESTORE: IsDeleted = false)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GeriYukle(int id)
        {
            var etkinlik = await _context.Etkinlikler.FirstOrDefaultAsync(e => e.Id == id && e.IsDeleted);
            if (etkinlik != null)
            {
                etkinlik.IsDeleted = false;
                etkinlik.DeletedAt = null;
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = $"'{etkinlik.Ad}' etkinliği başarıyla geri yüklendi ve ana listeye alındı.";
            }
            return RedirectToAction(nameof(Silinenler));
        }

        // 5. Bilet / Başvuru Listesi + Filtreleme + StatusLookup Dropdown
        public async Task<IActionResult> BiletListesi(int? statusId, string? arama)
        {
            var sorgu = _context.Biletler
                .Include(b => b.Etkinlik)
                .Include(b => b.Kullanici)
                .Include(b => b.Status)
                .Include(b => b.Belgeler)
                .AsQueryable();

            if (statusId.HasValue && statusId.Value > 0)
                sorgu = sorgu.Where(b => b.StatusId == statusId.Value);

            if (!string.IsNullOrWhiteSpace(arama))
                sorgu = sorgu.Where(b => b.Kullanici!.AdSoyad.Contains(arama) || b.Etkinlik!.Ad.Contains(arama));

            ViewBag.Durumlar = await _context.StatusLookups.ToListAsync();
            ViewBag.SeciliStatusId = statusId;
            ViewBag.Arama = arama;

            var liste = await sorgu.OrderByDescending(b => b.SatinAlmaTarihi).ToListAsync();
            return View(liste);
        }

        // 6. Admin Durum Değiştirme (Lookup Table Entegrasyonu)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumGuncelle(int biletId, int statusId)
        {
            var bilet = await _context.Biletler.FindAsync(biletId);
            if (bilet != null && await _context.StatusLookups.AnyAsync(s => s.Id == statusId))
            {
                bilet.StatusId = statusId;
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = $"#{biletId} numaralı kaydın durumu güncellendi.";
            }
            return RedirectToAction(nameof(BiletListesi));
        }

        // 7. Kullanıcı ve Rol Yönetimi
        public async Task<IActionResult> KullaniciRolYonetimi()
        {
            var kullanicilar = await _context.Kullanicilar
                .Include(k => k.Rol)
                .Select(k => new KullaniciRolViewModel
                {
                    KullaniciId = k.Id,
                    AdSoyad = k.AdSoyad,
                    Email = k.Email,
                    MevcutRolId = k.RolId,
                    MevcutRolAdi = k.Rol!.RolAdi
                })
                .ToListAsync();

            ViewBag.Roller = await _context.Roller.ToListAsync();
            return View(kullanicilar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RolAta(int kullaniciId, int yeniRolId)
        {
            int aktifAdminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (kullaniciId == aktifAdminId && yeniRolId != 1)
            {
                TempData["Hata"] = "Güvenlik Kuralı: Kendi yöneticilik (Admin) yetkinizi kaldıramazsınız!";
                return RedirectToAction(nameof(KullaniciRolYonetimi));
            }

            var kullanici = await _context.Kullanicilar.FindAsync(kullaniciId);
            if (kullanici != null && await _context.Roller.AnyAsync(r => r.Id == yeniRolId))
            {
                kullanici.RolId = yeniRolId;
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = $"{kullanici.AdSoyad} adlı kullanıcının rolü güncellendi.";
            }

            return RedirectToAction(nameof(KullaniciRolYonetimi));
        }

        // 8. Filtre Uyumlu Excel Dışa Aktarma (.xlsx)
        public async Task<IActionResult> ExcelIndir(int? statusId, string? arama)
        {
            var sorgu = _context.Biletler
                .Include(b => b.Etkinlik)
                .Include(b => b.Kullanici)
                .Include(b => b.Status)
                .Include(b => b.Belgeler)
                .AsQueryable();

            if (statusId.HasValue && statusId.Value > 0)
                sorgu = sorgu.Where(b => b.StatusId == statusId.Value);

            if (!string.IsNullOrWhiteSpace(arama))
                sorgu = sorgu.Where(b => b.Kullanici!.AdSoyad.Contains(arama) || b.Etkinlik!.Ad.Contains(arama));

            var veriler = await sorgu.OrderByDescending(b => b.SatinAlmaTarihi).ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Kayit Listesi");

            string[] basliklar = { "Kayıt ID", "Ad Soyad", "E-Posta", "Etkinlik", "Adet", "Başvuru Tarihi", "Onay Durumu", "Yüklenen Belge Sayısı" };
            for (int i = 0; i < basliklar.Length; i++)
            {
                var hucre = worksheet.Cell(1, i + 1);
                hucre.Value = basliklar[i];
                hucre.Style.Font.Bold = true;
                hucre.Style.Fill.BackgroundColor = XLColor.DarkSlateBlue;
                hucre.Style.Font.FontColor = XLColor.White;
            }

            int satir = 2;
            foreach (var item in veriler)
            {
                worksheet.Cell(satir, 1).Value = item.Id;
                worksheet.Cell(satir, 2).Value = item.Kullanici?.AdSoyad;
                worksheet.Cell(satir, 3).Value = item.Kullanici?.Email;
                worksheet.Cell(satir, 4).Value = item.Etkinlik?.Ad;
                worksheet.Cell(satir, 5).Value = item.Adet;
                worksheet.Cell(satir, 6).Value = item.SatinAlmaTarihi.ToString("dd.MM.yyyy HH:mm");
                worksheet.Cell(satir, 7).Value = item.Status?.StatusName;
                worksheet.Cell(satir, 8).Value = item.Belgeler?.Count ?? 0;
                satir++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var icerik = stream.ToArray();

            string dosyaAdi = $"Kayit_Listesi_{DateTime.Now:yyyyMMdd}.xlsx";
            return File(icerik, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", dosyaAdi);
        }

        // 9. Dinamik PDF Raporu Üretimi (QuestPDF)
        public async Task<IActionResult> PdfRaporIndir(int? statusId, string? arama)
        {
            var sorgu = _context.Biletler
                .Include(b => b.Etkinlik)
                .Include(b => b.Kullanici)
                .Include(b => b.Status)
                .Include(b => b.Belgeler)
                .AsQueryable();

            if (statusId.HasValue && statusId.Value > 0)
                sorgu = sorgu.Where(b => b.StatusId == statusId.Value);

            if (!string.IsNullOrWhiteSpace(arama))
                sorgu = sorgu.Where(b => b.Kullanici!.AdSoyad.Contains(arama) || b.Etkinlik!.Ad.Contains(arama));

            var veriler = await sorgu.OrderByDescending(b => b.SatinAlmaTarihi).ToListAsync();

            var pdfBelgesi = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("ETKİNLİK BİLETLEME VE BAŞVURU SİSTEMİ").Bold().FontSize(14).FontColor(Colors.Blue.Darken3);
                            col.Item().Text("Resmi Kayıt ve Onay Durumu Raporu").FontSize(11).FontColor(Colors.Grey.Darken1);
                        });
                        row.ConstantItem(150).AlignRight().Text($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}").FontSize(9);
                    });

                    page.Content().PaddingVertical(15).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(35);
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.ConstantColumn(55);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Blue.Darken3).Padding(5).Text("ID").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(5).Text("Ad Soyad").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(5).Text("Etkinlik").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(5).Text("Başvuru Tarihi").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(5).Text("Onay Durumu").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(5).Text("Belge").FontColor(Colors.White).Bold();
                        });

                        foreach (var item in veriler)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.Id.ToString());
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.Kullanici?.AdSoyad ?? "-");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.Etkinlik?.Ad ?? "-");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.SatinAlmaTarihi.ToString("dd.MM.yyyy"));
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.Status?.StatusName ?? "-");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{item.Belgeler?.Count ?? 0} Adet");
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Sayfa ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            });

            byte[] pdfBytes = pdfBelgesi.GeneratePdf();
            return File(pdfBytes, "application/pdf", $"Onay_Raporu_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}
