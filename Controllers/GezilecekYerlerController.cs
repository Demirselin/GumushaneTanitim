
using Microsoft.AspNetCore.Mvc;
using GumushaneTanitim.Models;

namespace GumushaneTanitim.Controllers
{
    public class GezilecekYerlerController : Controller
    {
        public IActionResult Index()
        {
            var yerler = new List<GezilecekYer>
            {
                new GezilecekYer
                {
                    Id = 1,
                    Baslik = "Karaca Mağarası",
                    Aciklama = "Büyüleyici sarkıt ve dikitleriyle Gümüşhane'nin en özel doğal güzelliklerinden biri.",
                    Konum = "Torul",
                    Kategori = "Doğa",
                    ResimUrl = "/images/karaca-magarasi.jpg"                },
                new GezilecekYer
                {
                    Id = 2,
                    Baslik = "Tomara Şelalesi",
                    Aciklama = "Kayaların arasından doğan sularıyla etkileyici bir doğa manzarası.",
                    Konum = "Şiran",
                    Kategori = "Şelale",
                    ResimUrl = "/images/tomara-selalesi.jpg"
                },
                new GezilecekYer
                {
                    Id = 3,
                    Baslik = "Limni Gölü",
                    Aciklama = "Ormanlarla çevrili, huzurlu atmosferiyle doğa severlerin uğrak noktası.",
                    Konum = "Torul",
                    Kategori = "Göl",
                    ResimUrl = "/images/Limni-golu.jpg"
                },
                new GezilecekYer
                {
                    Id = 4,
                    Baslik = "Santa Harabeleri",
                    Aciklama = "Tarihi taş yapıları ve kendine özgü mimarisiyle geçmişten izler taşıyor.",
                    Konum = "Dumanlı",
                    Kategori = "Tarih",
                    ResimUrl = "/images/santa-harabeleri.jpg"
                },
                 new GezilecekYer
                {
                    Id = 5,
                    Baslik = "Artebel Gölleri Tabiat Parkı",
                    Aciklama = "Tarihi taş yapıları ve kendine özgü mimarisiyle geçmişten izler taşıyor.",
                    Konum = "Dumanlı",
                    Kategori = "Tarih",
                    ResimUrl = "/images/artebel-golu.jpg"
                },
                  new GezilecekYer
                {
                    Id = 6,
                    Baslik = "Örümcek Ormanı Tabiat Koruma Alanı",
                    Aciklama = "Tarihi taş yapıları ve kendine özgü mimarisiyle geçmişten izler taşıyor.",
                    Konum = "Dumanlı",
                    Kategori = "Tarih",
                    ResimUrl = "/images/artebel-golu.jpg"
                },
                  new GezilecekYer
                {
                    Id = 7,
                    Baslik = "Çağlayandibi Şelalesi Tabiat Parkı",
                    Aciklama = "Tarihi taş yapıları ve kendine özgü mimarisiyle geçmişten izler taşıyor.",
                    Konum = "Dumanlı",
                    Kategori = "Tarih",
                    ResimUrl = "/images/caglayandibi-tabiat.jpeg"
                },

                 new GezilecekYer
                {
                    Id = 8,
                    Baslik = "İkizevler Kent Müzesi",
                    Aciklama = "Tarihi taş yapıları ve kendine özgü mimarisiyle geçmişten izler taşıyor.",
                    Konum = "Dumanlı",
                    Kategori = "Tarih",
                    ResimUrl = "/images/ikizevler.jpeg"
                },
                   new GezilecekYer
                {
                    Id = 9,
                    Baslik = "Karşıyaka Tabiat Parkı",
                    Aciklama = "Tarihi taş yapıları ve kendine özgü mimarisiyle geçmişten izler taşıyor.",
                    Konum = "Dumanlı",
                    Kategori = "Tarih",
                    ResimUrl = "/images/caglayandibi-tabiat.jpeg"
                },
                    new GezilecekYer
                {
                    Id = 10,
                    Baslik = "Köse Tabiat Parkı",
                    Aciklama = "Tarihi taş yapıları ve kendine özgü mimarisiyle geçmişten izler taşıyor.",
                    Konum = "Dumanlı",
                    Kategori = "Tarih",
                    ResimUrl = "/images/kose-tabiat.jpg"
                },
                     new GezilecekYer
                {
                    Id = 11,
                    Baslik = "Kov Kalesi",
                    Aciklama = "Tarihi taş yapıları ve kendine özgü mimarisiyle geçmişten izler taşıyor.",
                    Konum = "Dumanlı",
                    Kategori = "Tarih",
                    ResimUrl = "/images/kov-kalesi.jpg"
                },
                          new GezilecekYer
                {
                    Id = 12,
                    Baslik = "Örümcek Ormanı Tabiat Koruma Alanı",
                    Aciklama = "Tarihi taş yapıları ve kendine özgü mimarisiyle geçmişten izler taşıyor.",
                    Konum = "Dumanlı",
                    Kategori = "Tarih",
                    ResimUrl = "/images/orumcektabiatkorumalani.jpg"
                },

                 new GezilecekYer
                {
                    Id = 13,
                    Baslik = "Satala (Sadak) Antik Kenti",
                    Aciklama = "Tarihi taş yapıları ve kendine özgü mimarisiyle geçmişten izler taşıyor.",
                    Konum = "Dumanlı",
                    Kategori = "Tarih",
                    ResimUrl = "/images/satala-antik.jpg"
                },

            };

            return View(yerler);
        }
    }
}
