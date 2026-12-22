# Etkinlik Biletleme ve Başvuru Sistemi

ASP.NET Core MVC ile geliştirilmiş; rol tabanlı yetkilendirme, çoklu dinamik filtreleme, yönetici onaylı belge yükleme, Excel/PDF raporlama ve Soft Delete (Geçici Silme) özelliklerini içeren web uygulamasıdır.

## Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET), Entity Framework Core
- **Veritabanı:** SQL Server (Code First)
- **Kimlik Doğrulama & Güvenlik:** Cookie Authentication, SHA-256 Şifre Hashleme, Anti-Forgery Token
- **Raporlama:** ClosedXML (Excel `.xlsx`), QuestPDF (Dinamik PDF)
- **Arayüz:** Bootstrap 5, Bootstrap Icons

## Özellikler
- **Dashboard (Karşılama Ekranı):** Canlı istatistik kartları ve modül yönlendirme kartları.
- **Dinamik Filtreleme:** `IQueryable` ve `GET` metodu ile metin arama, kategori, mekan, fiyat ve tarih aralığı filtreleme.
- **Rol Tabanlı Yetkilendirme:** `Admin` ve `User` rolleri, yönetim panelinden dinamik rol atama.
- **Soft Delete (Çöp Kutusu):** Etkinlikler fiziksel olarak silinmez; `IsDeleted = true` olarak işaretlenir ve **Çöp Kutusu** sayfasından geri yüklenebilir (`Restore`).
- **Onay Sonrası Belge Yükleme:** Yönetici onayı alan kayıtlar için uzantı ve boyut kontrollü dosya yükleme.

## Kurulum ve Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/smyrdeniz/EtkinlikBiletleme.git](https://github.com/smyrdeniz/EtkinlikBiletleme.git)
