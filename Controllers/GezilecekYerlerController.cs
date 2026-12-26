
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
                    Aciklama = "Buzul gölleri,yemyeşil doğası ve eşsiz manzaralarıyla doğaseverlerin ilgisini çekiyor. ",
                    Konum = "Torul",
                    Kategori = "Tarih",
                    ResimUrl = "/images/artebel-golu.jpg"
                },
                  new GezilecekYer
                {
                    Id = 6,
                    Baslik = "Örümcek Ormanı Tabiat Koruma Alanı",
                    Aciklama = "Yaşları yüzlerce yılı bulan görkemli ağaçlarıyla doğal bir orman mirası sunuyor.",
                    Konum = "Kürtün",
                    Kategori = "Doğa",
                    ResimUrl = "/images/orumcek-park.jpg"
                },
                  new GezilecekYer
                {
                    Id = 7,
                    Baslik = "Çağlayandibi Şelalesi Tabiat Parkı",
                    Aciklama = "Gürül gürül akan şelalesi ve yemyeşil çevresiyle huzurlu bir doğa ortamı oluşturuyor",
                    Konum = "Kürtün",
                    Kategori = "Doğa",
                    ResimUrl = "/images/caglayandibi-tabiat.jpeg"
                },

                 new GezilecekYer
                {
                    Id = 8,
                    Baslik = "İkizevler Kent Müzesi",
                    Aciklama = "Gümüşhanenin tarihi,kültürel değerleri ve geleneksel yaşamına ait eserleri ziyaretçilerle buluşturuyor.",
                    Konum = "Merkez",
                    Kategori = "Tarih",
                    ResimUrl = "/images/ikizevler.jpeg"
                },
                   new GezilecekYer
                {
                    Id = 9,
                    Baslik = "Karşıyaka Tabiat Parkı",
                    Aciklama = "Doğal güzellikleri ve sakin atmosferiyle şehir hayatından uzaklaşmak isteyenlere keyifli bir alan sunuyor.",
                    Konum = "Merkez",
                    Kategori = "Doğa",
                    ResimUrl = "/images/caglayandibi-tabiat.jpeg"
                },
                    new GezilecekYer
                {
                    Id = 10,
                    Baslik = "Köse Tabiat Parkı",
                    Aciklama = "Geniş yeşil alanları ve temiz havasıyla doğayla iç içe vakit geçirme imkanı sağlıyor",
                    Konum = "Köse",
                    Kategori = "Tarih",
                    ResimUrl = "/images/kose-tabiat.jpg"
                },
                     new GezilecekYer
                {
                    Id = 11,
                    Baslik = "Kov Kalesi",
                    Aciklama = "Tarihi taş yapıları ve kendine özgü mimarisiyle geçmişten izler taşıyor.",
                    Konum = "Merkez",
                    Kategori = "Tarih",
                    ResimUrl = "/images/kov-kalesi.jpg"
                },

                 new GezilecekYer
                {
                    Id = 12,
                    Baslik = "Satala (Sadak) Antik Kenti",
                    Aciklama = "Tarihi taş yapıları ve kendine özgü mimarisiyle geçmişten izler taşıyor.",
                    Konum = "Kelkit",
                    Kategori = "Tarih",
                    ResimUrl = "/images/satala-antik.jpg"
                },

            };

            return View(yerler);
        }
    }
}
