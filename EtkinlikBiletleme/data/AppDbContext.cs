using EtkinlikBiletleme.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace EtkinlikBiletleme.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Rol> Roller { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Mekan> Mekanlar { get; set; }
        public DbSet<Etkinlik> Etkinlikler { get; set; }
        public DbSet<Bilet> Biletler { get; set; }
        public DbSet<StatusLookup> StatusLookups { get; set; }
        public DbSet<Belge> Belgeler { get; set; }

        public static string SifreHashle(string sifre)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(sifre));
            return Convert.ToBase64String(bytes);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Çoklu cascade delete çakışmasını önleme
            modelBuilder.Entity<Belge>()
                .HasOne(b => b.Kullanici)
                .WithMany(k => k.Belgeler)
                .HasForeignKey(b => b.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);

            // 1. Roller (Ödev gereksinimi: Admin, User)
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, RolAdi = "Admin" },
                new Rol { Id = 2, RolAdi = "User" }
            );

            // 2. Durum Referans Tablosu (StatusLookup Seed Data)
            modelBuilder.Entity<StatusLookup>().HasData(
                new StatusLookup { Id = 1, StatusName = "Beklemede", BadgeColor = "warning", Description = "Yönetici onayı bekleniyor." },
                new StatusLookup { Id = 2, StatusName = "İnceleniyor", BadgeColor = "info", Description = "Kayıt yönetici tarafından inceleniyor." },
                new StatusLookup { Id = 3, StatusName = "Onaylandı", BadgeColor = "success", Description = "Onaylandı, belge yüklenebilir." },
                new StatusLookup { Id = 4, StatusName = "Reddedildi", BadgeColor = "danger", Description = "Başvuru/Bilet talebi reddedildi." }
            );

            // 3. Yardımcı Tablolar (Kategori & Mekan)
            modelBuilder.Entity<Kategori>().HasData(
                new Kategori { Id = 1, KategoriAdi = "Konser", AktifMi = true },
                new Kategori { Id = 2, KategoriAdi = "Tiyatro", AktifMi = true },
                new Kategori { Id = 3, KategoriAdi = "Sinema", AktifMi = true },
                new Kategori { Id = 4, KategoriAdi = "Seminer / Konferans", AktifMi = true }
            );

            modelBuilder.Entity<Mekan>().HasData(
                new Mekan { Id = 1, MekanAdi = "Harbiye Açıkhava", Sehir = "İstanbul" },
                new Mekan { Id = 2, MekanAdi = "AKM Aspendos Salonu", Sehir = "Antalya" },
                new Mekan { Id = 3, MekanAdi = "Büyük Tiyatro", Sehir = "Ankara" }
            );

            // 4. Varsayılan Admin Kullanıcısı (Şifre: 1234 -> SHA256 Hash)
            modelBuilder.Entity<Kullanici>().HasData(
                new Kullanici
                {
                    Id = 1,
                    AdSoyad = "Sistem Yöneticisi",
                    Email = "admin@etkinlik.com",
                    Sifre = SifreHashle("1234"),
                    RolId = 1
                }
            );
            // 5. Filtreleme Testi İçin 12 Adet Örnek Etkinlik (Seed Data)
            modelBuilder.Entity<Etkinlik>().HasData(
                new Etkinlik { Id = 1, Ad = "Senfoni Orkestrası Gala Gecesi", KategoriId = 1, MekanId = 1, Tarih = new DateTime(2026, 12, 20, 20, 30, 0), Fiyat = 450, Kapasite = 200 },
                new Etkinlik { Id = 2, Ad = "Hamlet - Modern Uyarlama", KategoriId = 2, MekanId = 3, Tarih = new DateTime(2026, 12, 22, 19, 30, 0), Fiyat = 250, Kapasite = 150 },
                new Etkinlik { Id = 3, Ad = "Yapay Zeka ve Gelecek Zirvesi", KategoriId = 4, MekanId = 2, Tarih = new DateTime(2026, 12, 25, 10, 0, 0), Fiyat = 100, Kapasite = 300 },
                new Etkinlik { Id = 4, Ad = "Akustik Rock Festivali", KategoriId = 1, MekanId = 1, Tarih = new DateTime(2026, 12, 28, 18, 0, 0), Fiyat = 600, Kapasite = 500 },
                new Etkinlik { Id = 5, Ad = "Kış Kısa Film Seçkisi", KategoriId = 3, MekanId = 2, Tarih = new DateTime(2027, 1, 5, 16, 0, 0), Fiyat = 120, Kapasite = 120 },
                new Etkinlik { Id = 6, Ad = "Bir Delinin Hatıra Defteri", KategoriId = 2, MekanId = 3, Tarih = new DateTime(2027, 1, 8, 20, 0, 0), Fiyat = 220, Kapasite = 180 },
                new Etkinlik { Id = 7, Ad = "Caz Geceleri: İstanbul", KategoriId = 1, MekanId = 1, Tarih = new DateTime(2027, 1, 12, 21, 0, 0), Fiyat = 520, Kapasite = 160 },
                new Etkinlik { Id = 8, Ad = "Siber Güvenlik Çalıştayı", KategoriId = 4, MekanId = 3, Tarih = new DateTime(2027, 1, 15, 13, 30, 0), Fiyat = 75, Kapasite = 100 },
                new Etkinlik { Id = 9, Ad = "Bağımsız Sinema Günleri", KategoriId = 3, MekanId = 2, Tarih = new DateTime(2027, 1, 18, 19, 0, 0), Fiyat = 140, Kapasite = 140 },
                new Etkinlik { Id = 10, Ad = "Cimri - Klasik Tiyatro", KategoriId = 2, MekanId = 2, Tarih = new DateTime(2027, 1, 22, 20, 0, 0), Fiyat = 280, Kapasite = 200 },
                new Etkinlik { Id = 11, Ad = "Anadolu Ezgileri Konseri", KategoriId = 1, MekanId = 3, Tarih = new DateTime(2027, 1, 26, 20, 30, 0), Fiyat = 320, Kapasite = 250 },
                new Etkinlik { Id = 12, Ad = "Girişimcilik ve Yazılım Paneli", KategoriId = 4, MekanId = 1, Tarih = new DateTime(2027, 1, 30, 14, 0, 0), Fiyat = 50, Kapasite = 400 }
            );

        }
    }
}