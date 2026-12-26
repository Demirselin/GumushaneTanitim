using Microsoft.AspNetCore.Mvc;

namespace GumushaneTanitim.Controllers
{
    public class GaleriController : Controller
    {
        public IActionResult Index()
        {
            var fotograflar = new List<string>
            {
                // Gezilecek Yerler
                "/images/karaca-magarasi.jpg",
                "/images/tomara-selalesi.jpg",
                "/images/Limni-golu.jpg",
                "/images/santa-harabeleri.jpg",
                "/images/artebel-golu.jpg",

                // Yöresel Lezzetler
                "/images/gendime-pilavi.jpg",
                "/images/evelik-dolmasi.jfif",
                "/images/kartol-yahnisi.jpg",
                "/images/lemis.jpg",
                "/images/fasulyetursu.jpg",
                "/images/eriste-corbasi.jpg",
                "/images/pestil.jpg",
                "/images/kome.jpeg",
                "/images/siron.jfif",
                "/images/fasulye-bulgurlusu.jpeg",
                "/images/borani.jpg",
                "/images/katikli-corba.jpg",
                "/images/kete.jpg",

                // Kültür ve Tarih
                "/images/satala-antik.jpg",
                "/images/kov-kalesi.jpg",
                "/images/ikizevler.jpeg",
                "/images/karsiyaka-tabiat.jpg",
                "/images/gumushane-evleri.jfif",
                "/images/halk-oyunlari.jpeg",
                "/images/gumus-islemeciligi.jpg",
                "/images/yayla-kulturu.jpg",
                "/images/geleneksel-kiyafetler.jpg",
                "/images/suleymaniye.jpeg",
                "/images/ipek-yolu.jpg"
            };

            return View(fotograflar);
        }
    }
}
