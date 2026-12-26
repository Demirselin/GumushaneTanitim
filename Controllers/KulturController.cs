using GumushaneTanitim.Models;
using Microsoft.AspNetCore.Mvc;

namespace GumushaneTanitim.Controllers
{
    public class KulturController : Controller
    {
        public IActionResult Index()
        {
            var kulturler = new List<Kultur>
            {
                new Kultur
                {
                    Id = 1,
                    Baslik = "Santa Harabeleri",
                    Aciklama = "Taş evleri, kiliseleri ve kendine özgü mimarisiyle geçmişten izler taşıyan tarihi yerleşim alanıdır.",
                    Kategori = "Tarihi Yapı",
                    Konum = "Dumanlı Köyü, merkez",
                    ResimUrl = "/images/santa-harabeleri.jpg"
                },

                new Kultur
                {
                    Id = 2,
                    Baslik = "Satala Antik Kenti",
                    Aciklama = "Roma döneminde önemli bir askeri yerleşim olan Satala, Gümüşhane'nin köklü tarihini yansıtır.",
                    Kategori = "Antik Kent",
                    Konum = "Sadak Köyü, Kelkit",
                    ResimUrl = "/images/satala-antik.jpg"
                },

                new Kultur
                {
                    Id = 3,
                    Baslik = "Kov Kalesi",
                    Aciklama = "Orta Çağ'dan günümüze ulaşan kale, etkileyici konumu ve taş mimarisiyle dikkat çeker.",
                    Kategori = "Tarihi Yapı",
                    Konum = "Kov Köyü, merkez",
                    ResimUrl = "/images/kov-kalesi.jpg"
                },

                new Kultur
                {
                    Id = 4,
                    Baslik = "İkizevler Kent Müzesi",
                    Aciklama = "Gümüşhane'nin geçmiş yaşamını, geleneklerini ve kültürel mirasını tanıtan müzedir.",
                    Kategori = "Müze",
                    Konum = "Merkez",
                    ResimUrl = "/images/ikizevler.jpeg"
                },

                new Kultur
                {
                    Id = 5,
                    Baslik = "Karşıyaka Tabiat Parkı",
                    Aciklama = "Doğal güzellikleri ve dinlenme alanlarıyla Gümüşhane'nin doğal yaşamını tanıtan önemli alanlardan biridir.",
                    Kategori = "Doğal Miras",
                    Konum = "Merkez",
                    ResimUrl = "/images/karsiyaka-tabiat.jpg"
                },

                new Kultur
                {
                    Id = 6,
                    Baslik = "Gümüşhane Evleri",
                    Aciklama = "Geleneksel taş mimarisi, ahşap detayları ve özgün yapısıyla şehrin geçmiş yaşam kültürünü yansıtır.",
                    Kategori = "Mimari",
                    Konum = "Gümüşhane Merkez",
                    ResimUrl = "/images/gumushane-evleri.jfif"
                },

                new Kultur
                {
                    Id = 7,
                    Baslik = "Gümüşhane Halk Oyunları",
                    Aciklama = "Yöresel müzikler eşliğinde oynanan halk oyunları, bölgenin geleneksel kültürünü ve sosyal yaşamını yansıtır.",
                    Kategori = "Gelenek",
                    Konum = "Gümüşhane",
                    ResimUrl = "/images/halk-oyunlari.jpeg"
                },

                new Kultur
                {
                    Id = 8,
                    Baslik = "Gümüş İşlemeciliği",
                    Aciklama = "Şehrin adıyla özdeşleşen gümüş işleme geleneği, el sanatları kültürünün önemli bir parçasıdır.",
                    Kategori = "El Sanatı",
                    Konum = "Gümüşhane",
                    ResimUrl = "/images/gumus-islemeciligi.jpg"
                },

                new Kultur
                {
                    Id = 9,
                    Baslik = "Yayla Kültürü",
                    Aciklama = "Yüksek rakımlı yaylalarda sürdürülen geleneksel yaşam, hayvancılık ve dayanışma kültürünü yaşatır.",
                    Kategori = "Gelenek",
                    Konum = "Gümüşhane Yaylaları",
                    ResimUrl = "/images/yayla-kulturu.jpg"
                },

                new Kultur
                {
                    Id = 10,
                    Baslik = "Gümüşhane'nin Geleneksel Kıyafetleri",
                    Aciklama = "Yöresel kıyafetler, geçmişten günümüze taşınan kültürel kimliğin ve el işçiliğinin izlerini taşır.",
                    Kategori = "Gelenek",
                    Konum = "Gümüşhane",
                    ResimUrl = "/images/geleneksel-kiyafetler.jpg"
                },

                new Kultur
                {
                    Id = 11,
                    Baslik = "Süleymaniye Mahallesi",
                    Aciklama = "Eski Gümüşhane olarak bilinen bu tarihi mahalle, geçmişteki ticaret ve yerleşim yaşamını yansıtır.",
                    Kategori = "Tarihi Yerleşim",
                    Konum = "Merkez",
                    ResimUrl = "/images/suleymaniye.jpeg"
                },
                new Kultur
                {
                    Id = 12,
                    Baslik = "Gümüşhane'nin Tarihi İpek Yolu",
                    Aciklama = "Bölgeden geçen tarihi ticaret güzergâhları, Gümüşhane'nin geçmişteki ekonomik ve kültürel önemini ortaya koyar.",
                    Kategori = "Tarih",
                    Konum = "Gümüşhane",
                    ResimUrl = "/images/ipek-yolu.jpg"
                }
            };
            return View(kulturler);
        }
    }
}
