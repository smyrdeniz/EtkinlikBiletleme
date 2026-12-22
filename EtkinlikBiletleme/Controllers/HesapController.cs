using EtkinlikBiletleme.Data;
using EtkinlikBiletleme.Models;
using EtkinlikBiletleme.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EtkinlikBiletleme.Controllers
{
    public class HesapController : Controller
    {
        private readonly AppDbContext _context;
        public HesapController(AppDbContext context) => _context = context;

        public IActionResult Giris() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(string email, string sifre)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(sifre))
            {
                ViewBag.Hata = "E-posta ve şifre alanları boş bırakılamaz.";
                return View();
            }

            string hashliSifre = AppDbContext.SifreHashle(sifre);

            var kullanici = await _context.Kullanicilar
                .Include(k => k.Rol)
                .FirstOrDefaultAsync(k => k.Email == email && k.Sifre == hashliSifre);

            if (kullanici != null)
            {
                // Cookie Authentication Claims Oluşturma
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
                    new Claim(ClaimTypes.Name, kullanici.AdSoyad),
                    new Claim(ClaimTypes.Email, kullanici.Email),
                    new Claim(ClaimTypes.Role, kullanici.Rol!.RolAdi)
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));

                // Geriye dönük uyumluluk için Session bilgilerini de tutuyoruz
                HttpContext.Session.SetString("KullaniciAd", kullanici.AdSoyad);
                HttpContext.Session.SetString("KullaniciEmail", kullanici.Email);
                HttpContext.Session.SetString("RolAdi", kullanici.Rol.RolAdi);

                if (kullanici.Rol.RolAdi == "Admin")
                    return RedirectToAction("Index", "Etkinlik");

                return RedirectToAction("Index", "Bilet");
            }

            ViewBag.Hata = "E-posta adresi veya şifre hatalı!";
            return View();
        }

        public IActionResult Kayit() => View(new RegisterViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kayit(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _context.Kullanicilar.AnyAsync(k => k.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Bu e-posta adresi zaten sistemde kayıtlı!");
                return View(model);
            }

            var yeniKullanici = new Kullanici
            {
                AdSoyad = model.AdSoyad,
                Email = model.Email,
                Sifre = AppDbContext.SifreHashle(model.Sifre), // Düz metin değil SHA256 Hash
                RolId = 2 // Otomatik standart "User" rolü
            };

            _context.Kullanicilar.Add(yeniKullanici);
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Kayıt işleminiz başarıyla tamamlandı. Giriş yapabilirsiniz.";
            return RedirectToAction("Giris");
        }

        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Giris");
        }

        public IActionResult ErisimReddedildi() => View();
    }
}