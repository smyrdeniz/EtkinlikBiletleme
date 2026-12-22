using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EtkinlikBiletleme.Migrations
{
    /// <inheritdoc />
    public partial class SoftDeleteEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kategoriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategoriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mekanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MekanAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sehir = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mekanlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RolAdi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roller", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StatusLookups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BadgeColor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusLookups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Etkinlikler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Fiyat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Kapasite = table.Column<int>(type: "int", nullable: false),
                    KategoriId = table.Column<int>(type: "int", nullable: false),
                    MekanId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etkinlikler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Etkinlikler_Kategoriler_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "Kategoriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Etkinlikler_Mekanlar_MekanId",
                        column: x => x.MekanId,
                        principalTable: "Mekanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kullanicilar_Roller_RolId",
                        column: x => x.RolId,
                        principalTable: "Roller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Biletler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EtkinlikId = table.Column<int>(type: "int", nullable: false),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    Adet = table.Column<int>(type: "int", nullable: false),
                    SatinAlmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsIptal = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Biletler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Biletler_Etkinlikler_EtkinlikId",
                        column: x => x.EtkinlikId,
                        principalTable: "Etkinlikler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Biletler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Biletler_StatusLookups_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusLookups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Belgeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrijinalDosyaAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KayitliDosyaAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DosyaYolu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YuklenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    BiletId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Belgeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Belgeler_Biletler_BiletId",
                        column: x => x.BiletId,
                        principalTable: "Biletler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Belgeler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Kategoriler",
                columns: new[] { "Id", "AktifMi", "KategoriAdi" },
                values: new object[,]
                {
                    { 1, true, "Konser" },
                    { 2, true, "Tiyatro" },
                    { 3, true, "Sinema" },
                    { 4, true, "Seminer / Konferans" }
                });

            migrationBuilder.InsertData(
                table: "Mekanlar",
                columns: new[] { "Id", "MekanAdi", "Sehir" },
                values: new object[,]
                {
                    { 1, "Harbiye Açıkhava", "İstanbul" },
                    { 2, "AKM Aspendos Salonu", "Antalya" },
                    { 3, "Büyük Tiyatro", "Ankara" }
                });

            migrationBuilder.InsertData(
                table: "Roller",
                columns: new[] { "Id", "RolAdi" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "User" }
                });

            migrationBuilder.InsertData(
                table: "StatusLookups",
                columns: new[] { "Id", "BadgeColor", "Description", "StatusName" },
                values: new object[,]
                {
                    { 1, "warning", "Yönetici onayı bekleniyor.", "Beklemede" },
                    { 2, "info", "Kayıt yönetici tarafından inceleniyor.", "İnceleniyor" },
                    { 3, "success", "Onaylandı, belge yüklenebilir.", "Onaylandı" },
                    { 4, "danger", "Başvuru/Bilet talebi reddedildi.", "Reddedildi" }
                });

            migrationBuilder.InsertData(
                table: "Etkinlikler",
                columns: new[] { "Id", "Ad", "DeletedAt", "Fiyat", "IsDeleted", "Kapasite", "KategoriId", "MekanId", "Tarih" },
                values: new object[,]
                {
                    { 1, "Senfoni Orkestrası Gala Gecesi", null, 450m, false, 200, 1, 1, new DateTime(2026, 12, 20, 20, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Hamlet - Modern Uyarlama", null, 250m, false, 150, 2, 3, new DateTime(2026, 12, 22, 19, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Yapay Zeka ve Gelecek Zirvesi", null, 100m, false, 300, 4, 2, new DateTime(2026, 12, 25, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "Akustik Rock Festivali", null, 600m, false, 500, 1, 1, new DateTime(2026, 12, 28, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "Kış Kısa Film Seçkisi", null, 120m, false, 120, 3, 2, new DateTime(2027, 1, 5, 16, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "Bir Delinin Hatıra Defteri", null, 220m, false, 180, 2, 3, new DateTime(2027, 1, 8, 20, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "Caz Geceleri: İstanbul", null, 520m, false, 160, 1, 1, new DateTime(2027, 1, 12, 21, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "Siber Güvenlik Çalıştayı", null, 75m, false, 100, 4, 3, new DateTime(2027, 1, 15, 13, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 9, "Bağımsız Sinema Günleri", null, 140m, false, 140, 3, 2, new DateTime(2027, 1, 18, 19, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, "Cimri - Klasik Tiyatro", null, 280m, false, 200, 2, 2, new DateTime(2027, 1, 22, 20, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, "Anadolu Ezgileri Konseri", null, 320m, false, 250, 1, 3, new DateTime(2027, 1, 26, 20, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 12, "Girişimcilik ve Yazılım Paneli", null, 50m, false, 400, 4, 1, new DateTime(2027, 1, 30, 14, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Kullanicilar",
                columns: new[] { "Id", "AdSoyad", "Email", "RolId", "Sifre" },
                values: new object[] { 1, "Sistem Yöneticisi", "admin@etkinlik.com", 1, "A6xnQhbz4Vx2HuGl4lXwZ5U2I8iziLRFnhP5eNfIRvQ=" });

            migrationBuilder.CreateIndex(
                name: "IX_Belgeler_BiletId",
                table: "Belgeler",
                column: "BiletId");

            migrationBuilder.CreateIndex(
                name: "IX_Belgeler_KullaniciId",
                table: "Belgeler",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Biletler_EtkinlikId",
                table: "Biletler",
                column: "EtkinlikId");

            migrationBuilder.CreateIndex(
                name: "IX_Biletler_KullaniciId",
                table: "Biletler",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Biletler_StatusId",
                table: "Biletler",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Etkinlikler_KategoriId",
                table: "Etkinlikler",
                column: "KategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_Etkinlikler_MekanId",
                table: "Etkinlikler",
                column: "MekanId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_RolId",
                table: "Kullanicilar",
                column: "RolId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Belgeler");

            migrationBuilder.DropTable(
                name: "Biletler");

            migrationBuilder.DropTable(
                name: "Etkinlikler");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "StatusLookups");

            migrationBuilder.DropTable(
                name: "Kategoriler");

            migrationBuilder.DropTable(
                name: "Mekanlar");

            migrationBuilder.DropTable(
                name: "Roller");
        }
    }
}
