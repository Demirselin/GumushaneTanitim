
using Microsoft.AspNetCore.Mvc;
using GumushaneTanitim.Models;

namespace GumushaneTanitim.Controllers
{
    public class LezzetlerController : Controller
    {
        public IActionResult Index()
        {
            var lezzetler = new List<Lezzet>
            {
                new Lezzet
                {
                    Id = 1,
                    Baslik = "Gendime Pilavı",
                    Aciklama = "Gümüşhane'nin meşhur pestili, dut pekmezi ve yöresel malzemelerle hazırlanan geleneksel bir lezzettir.",
                    Kategori = "Tatlı",
                    ResimUrl = "/images/pestil.jpg"
                },
                new Lezzet
                {
                    Id = 2,
                    Baslik = "Köme",
                    Aciklama = "Cevizlerin üzüm veya dut pekmeziyle hazırlanan özel karışıma batırılmasıyla yapılan yöresel tatlıdır.",
                    Kategori = "Tatlı",
                    ResimUrl = "/images/kome.jpg"
                },
                new Lezzet
                {
                    Id = 3,
                    Baslik = "Sirona",
                    Aciklama = "Yufka parçalarının yoğurt ve tereyağıyla buluştuğu geleneksel Karadeniz lezzetidir.",
                    Kategori = "Yemek",
                    ResimUrl = "/images/siron.jpg"
                },
                new Lezzet
                {
                    Id = 4,
                    Baslik = "Lemis",
                    Aciklama = "İnce hamurun içine yöresel iç harç konularak hazırlanan geleneksel bir hamur işidir.",
                    Kategori = "Hamur İşi",
                    ResimUrl = "/images/lemis.jpg"
                },
                new Lezzet
                {
                    Id = 5,
                    Baslik = "Fasulye Turşusu Kavurması",
                    Aciklama = "Yöresel fasulye turşusunun soğanla kavrulmasıyla hazırlanan sevilen bir ev yemeğidir.",
                    Kategori = "Yemek",
                    ResimUrl = "/images/fasulye-tursusu.jpg"
                },
                new Lezzet
                {
                    Id = 6,
                    Baslik = "Erişte",
                    Aciklama = "Geleneksel yöntemlerle hazırlanan, yöresel sofralarda yer bulan ev yapımı eriştedir.",
                    Kategori = "Hamur İşi",
                    ResimUrl = "/images/eriste.jpg"
                }
            };

            return View(lezzetler);
        }
    }
}
