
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
                // 1. GENDİME PİLAVI
                new Lezzet
                {
                    Id = 1,
                    Baslik = "Gendime Pilavı",
                    Aciklama = "Gümüşhane'nin geleneksel yemeklerinden biri olan gendime pilavı, buğday ve baklagillerle hazırlanır.",
                    Kategori = "Yemek",
                    ResimUrl = "/images/gendime-pilavi.jpg",

                    Malzemeler = new List<string>
                    {
                        "2 su bardağı aşurelik buğday (gendime)",
                        "1 su bardağı kuru fasulye",
                        "1 adet kuru soğan",
                        "2 yemek kaşığı tereyağı",
                        "1 yemek kaşığı salça",
                        "Tuz",
                        "Su"
                    },

                    Yapilis = new List<string>
                    {
                        "Gendimeyi ve kuru fasulyeyi bir gece önceden ayrı kaplarda ıslatın.",
                        "Baklagilleri yumuşayana kadar haşlayın.",
                        "Bir tencerede tereyağını eritin ve doğranmış soğanı kavurun.",
                        "Salçayı ekleyerek birkaç dakika daha kavurun.",
                        "Haşlanan gendime ve fasulyeyi tencereye ekleyin.",
                        "Üzerine sıcak su ve tuz ilave ederek kıvam alana kadar pişirin.",
                        "Sıcak olarak servis edin."
                    }
                },

                // 2. EVELİK DOLMASI
                new Lezzet
                {
                    Id = 2,
                    Baslik = "Evelik Dolması",
                    Aciklama = "Evelik yapraklarının yöresel iç harçla doldurulmasıyla hazırlanan geleneksel Gümüşhane yemeğidir.",
                    Kategori = "Yemek",
                    ResimUrl = "/images/evelik-dolmasi.jfif",

                    Malzemeler = new List<string>
                    {
                        "500 gram evelik yaprağı",
                        "1 su bardağı pirinç",
                        "150 gram kıyma",
                        "1 adet kuru soğan",
                        "1 yemek kaşığı salça",
                        "2 yemek kaşığı sıvı yağ",
                        "Tuz",
                        "Karabiber",
                        "Pul biber"
                    },

                    Yapilis = new List<string>
                    {
                        "Evelik yapraklarını temizleyip kısa süre sıcak suda yumuşatın.",
                        "Soğanı ince ince doğrayın.",
                        "Pirinç, kıyma, soğan, salça ve baharatları karıştırarak iç harcı hazırlayın.",
                        "Yaprakların içine harç koyup sarın.",
                        "Sarmaları tencereye düzenli şekilde dizin.",
                        "Üzerine sıcak su ekleyin.",
                        "Kısık ateşte pirinçler yumuşayana kadar pişirin."
                    }
                },

                // 3. KARTOL YAHNİSİ
                new Lezzet
                {
                    Id = 3,
                    Baslik = "Kartol Yahnisi",
                    Aciklama = "Patates, soğan ve yöresel baharatlarla hazırlanan geleneksel Gümüşhane ev yemeklerinden biridir.",
                    Kategori = "Yemek",
                    ResimUrl = "/images/kartol-yahnisi.jpg",

                    Malzemeler = new List<string>
                    {
                        "5 adet orta boy patates",
                        "1 adet kuru soğan",
                        "2 yemek kaşığı tereyağı",
                        "1 yemek kaşığı salça",
                        "İsteğe bağlı 200 gram kuşbaşı et",
                        "Tuz",
                        "Karabiber",
                        "Pul biber",
                        "Su"
                    },

                    Yapilis = new List<string>
                    {
                        "Patatesleri soyup iri küpler halinde doğrayın.",
                        "Soğanı yemeklik doğrayın.",
                        "Tencerede tereyağını eritip soğanları kavurun.",
                        "Et kullanıyorsanız ekleyip suyunu çekene kadar pişirin.",
                        "Salçayı ilave ederek kavurmaya devam edin.",
                        "Patatesleri ve baharatları ekleyin.",
                        "Üzerini geçecek kadar sıcak su ilave edin.",
                        "Patatesler yumuşayana kadar pişirin."
                    }
                },

                // 4. LEMİS
                new Lezzet
                {
                    Id = 4,
                    Baslik = "Lemis",
                    Aciklama = "İnce açılan hamurun yöresel iç harçla doldurulup sacda pişirilmesiyle hazırlanan geleneksel hamur işidir.",
                    Kategori = "Hamur İşi",
                    ResimUrl = "/images/lemis.jpg",

                    Malzemeler = new List<string>
                    {
                        "3 su bardağı un",
                        "1 su bardağı ılık su",
                        "1 çay kaşığı tuz",
                        "1 demet pazı veya ıspanak",
                        "1 adet kuru soğan",
                        "2 yemek kaşığı sıvı yağ",
                        "Pul biber"
                    },

                    Yapilis = new List<string>
                    {
                        "Un, su ve tuzu karıştırarak yumuşak bir hamur yoğurun.",
                        "Hamuru bezelere ayırıp dinlendirin.",
                        "Soğanı doğrayıp yağda kavurun.",
                        "Doğranmış pazı veya ıspanağı ekleyerek iç harcı hazırlayın.",
                        "Hamur bezelerini ince şekilde açın.",
                        "İç harcı hamurun yarısına yayın ve diğer yarısını üzerine kapatın.",
                        "Sacda veya tavada iki tarafını pişirin.",
                        "Sıcak servis edin."
                    }
                },

                // 5. FASULYE TURŞUSU KAVURMASI
                new Lezzet
                {
                    Id = 5,
                    Baslik = "Fasulye Turşusu Kavurması",
                    Aciklama = "Yöresel fasulye turşusunun soğanla kavrulmasıyla hazırlanan sevilen bir ev yemeğidir.",
                    Kategori = "Yemek",
                    ResimUrl = "/images/fasulyetursu.jpg",

                    Malzemeler = new List<string>
                    {
                        "2 su bardağı fasulye turşusu",
                        "1 adet kuru soğan",
                        "2 yemek kaşığı tereyağı",
                        "1 yemek kaşığı sıvı yağ",
                        "1 tatlı kaşığı pul biber"
                    },

                    Yapilis = new List<string>
                    {
                        "Fasulye turşusunu fazla tuzunu almak için sudan geçirin.",
                        "Fasulyeleri küçük parçalar halinde doğrayın.",
                        "Tavada tereyağı ve sıvı yağı ısıtın.",
                        "Doğranmış soğanları ekleyip pembeleşinceye kadar kavurun.",
                        "Fasulyeleri tavaya ekleyin.",
                        "Pul biber ilave ederek birkaç dakika daha kavurun.",
                        "Sıcak servis edin."
                    }
                },

                // 6. ERİŞTE
                new Lezzet
                {
                    Id = 6,
                    Baslik = "Erişte",
                    Aciklama = "Geleneksel yöntemlerle hazırlanan, yöresel sofralarda yer bulan ev yapımı eriştedir.",
                    Kategori = "Hamur İşi",
                    ResimUrl = "/images/eriste-corbasi.jpg",

                    Malzemeler = new List<string>
                    {
                        "3 su bardağı un",
                        "2 adet yumurta",
                        "Yarım su bardağı su",
                        "1 çay kaşığı tuz",
                        "2 yemek kaşığı tereyağı"
                    },

                    Yapilis = new List<string>
                    {
                        "Un, yumurta, su ve tuzu karıştırarak sertçe bir hamur yoğurun.",
                        "Hamuru dinlendirin.",
                        "Hamuru ince şekilde açın.",
                        "Açılan hamuru şeritler halinde kesin.",
                        "Erişteleri temiz bir bez üzerine sererek kurutun.",
                        "Kaynar tuzlu suda yumuşayana kadar haşlayın.",
                        "Süzdükten sonra tereyağıyla karıştırıp servis edin."
                    }
                },

                // 7. GÜMÜŞHANE PESTİLİ
                new Lezzet
                {
                    Id = 7,
                    Baslik = "Gümüşhane Pestili",
                    Aciklama = "Dut şırası, süt, un ve bal ile hazırlanan herle karışımının ince tabaka halinde serilip kurutulmasıyla yapılan meşhur yöresel lezzettir.",
                    Kategori = "Tatlı",
                    ResimUrl = "/images/pestil.jpg",

                    Malzemeler = new List<string>
                    {
                        "3 su bardağı dut pekmezi veya dut şırası",
                        "2 su bardağı süt",
                        "1 su bardağı un",
                        "2 yemek kaşığı nişasta",
                        "2 yemek kaşığı bal",
                        "İsteğe bağlı ceviz içi"
                    },

                    Yapilis = new List<string>
                    {
                        "Un ve nişastayı bir miktar soğuk sütle karıştırarak açın.",
                        "Dut şırasını veya pekmezi tencereye alın.",
                        "Kalan sütü ve hazırladığınız unlu karışımı ekleyin.",
                        "Sürekli karıştırarak koyulaşana kadar pişirin.",
                        "Balı ekleyip karıştırın.",
                        "Hazırlanan karışımı temiz ve düz bir yüzeye ince tabaka halinde yayın.",
                        "Güneşte veya uygun kurutma ortamında kurutun.",
                        "Kuruyan pestili keserek servis edin."
                    }
                },

                // 8. GÜMÜŞHANE KÖMESİ
                new Lezzet
                {
                    Id = 8,
                    Baslik = "Gümüşhane Kömesi",
                    Aciklama = "İpe dizilmiş ceviz içlerinin dut şırasından hazırlanan koyu karışıma batırılıp kurutulmasıyla elde edilen geleneksel tatlıdır.",
                    Kategori = "Tatlı",
                    ResimUrl = "/images/kome.jpeg",

                    Malzemeler = new List<string>
                    {
                        "2 su bardağı dut pekmezi veya dut şırası",
                        "1 su bardağı su",
                        "Yarım su bardağı un",
                        "2 yemek kaşığı nişasta",
                        "2 su bardağı ceviz içi",
                        "Pamuk ip ve iğne"
                    },

                    Yapilis = new List<string>
                    {
                        "Cevizleri dikkatlice ipe dizin.",
                        "Pekmez ve suyu tencereye alın.",
                        "Un ve nişastayı soğuk suyla ayrı bir kapta karıştırın.",
                        "Hazırladığınız karışımı pekmeze ekleyin.",
                        "Sürekli karıştırarak koyu bir kıvam elde edin.",
                        "İpe dizilmiş cevizleri hazırlanan karışıma batırın.",
                        "Fazla karışımın süzülmesini bekleyin.",
                        "Kömeleri asarak tamamen kuruyana kadar bekletin."
                    }
                },

                // 9. SİRON
                new Lezzet
                {
                    Id = 9,
                    Baslik = "Siron",
                    Aciklama = "Sacda pişirilen yufkaların rulo şeklinde sarılıp dilimlendikten sonra sarımsaklı yoğurt ve tereyağıyla buluştuğu yöresel yemektir.",
                    Kategori = "Hamur İşi",
                    ResimUrl = "/images/siron.jfif",

                    Malzemeler = new List<string>
                    {
                        "3 adet yufka",
                        "2 su bardağı yoğurt",
                        "2 diş sarımsak",
                        "2 yemek kaşığı tereyağı",
                        "1 yemek kaşığı salça",
                        "Tuz"
                    },

                    Yapilis = new List<string>
                    {
                        "Yufkaları rulo şeklinde sarın.",
                        "Ruloları küçük parçalar halinde kesin.",
                        "Parçaları fırın tepsisine dik şekilde dizin.",
                        "Önceden ısıtılmış fırında hafifçe kızartın.",
                        "Yoğurdu ezilmiş sarımsak ve tuzla karıştırın.",
                        "Tereyağında salçayı kavurun.",
                        "Fırından çıkan sironların üzerine sarımsaklı yoğurt dökün.",
                        "Üzerine tereyağlı sosu ekleyerek servis edin."
                    }
                },

                // 10. FASULYE BULGURLUSU
                new Lezzet
                {
                    Id = 10,
                    Baslik = "Fasulye Bulgurlusu",
                    Aciklama = "Taze fasulyelerin soğan ve salçayla kavrulup bulgur eklenerek pişirilmesiyle hazırlanan yöresel yemektir.",
                    Kategori = "Yemek",
                    ResimUrl = "/images/fasulye-bulgurlusu.jpeg",

                    Malzemeler = new List<string>
                    {
                        "500 gram taze fasulye",
                        "1 su bardağı pilavlık bulgur",
                        "1 adet kuru soğan",
                        "1 yemek kaşığı salça",
                        "2 yemek kaşığı tereyağı",
                        "1 tatlı kaşığı pul biber",
                        "Tuz",
                        "Su"
                    },

                    Yapilis = new List<string>
                    {
                        "Fasulyeleri yıkayıp küçük parçalar halinde doğrayın.",
                        "Soğanı yemeklik doğrayın.",
                        "Tencerede tereyağını eritip soğanı kavurun.",
                        "Salçayı ve doğranmış fasulyeleri ekleyin.",
                        "Fasulyeler hafif yumuşayana kadar kavurun.",
                        "Yıkanmış bulguru tencereye ilave edin.",
                        "Üzerine sıcak su ve tuz ekleyin.",
                        "Bulgur ve fasulyeler yumuşayana kadar pişirin.",
                        "İsteğe göre reyhan ve pul biberle servis edin."
                    }
                },

                // 11. BORANİ
                new Lezzet
                {
                    Id = 11,
                    Baslik = "Borani",
                    Aciklama = "Kuzu eti, ıspanak ve nohutun süzme yoğurtla bir araya gelmesiyle hazırlanan geleneksel Gümüşhane yemeğidir.",
                    Kategori = "Yemek",
                    ResimUrl = "/images/borani.jpg",

                    Malzemeler = new List<string>
                    {
                        "250 gram kuzu eti",
                        "1 demet ıspanak",
                        "1 su bardağı haşlanmış nohut",
                        "2 su bardağı yoğurt",
                        "1 adet kuru soğan",
                        "2 yemek kaşığı tereyağı",
                        "Tuz",
                        "Karabiber"
                    },

                    Yapilis = new List<string>
                    {
                        "Kuzu etini küçük parçalar halinde doğrayın.",
                        "Tencerede eti kendi suyunda pişirin.",
                        "Doğranmış soğanı ve tereyağını ekleyerek kavurun.",
                        "Yıkanmış ve doğranmış ıspanakları ilave edin.",
                        "Haşlanmış nohudu ekleyin.",
                        "Malzemeler yumuşayana kadar pişirin.",
                        "Yoğurdu ayrı bir kapta çırpın.",
                        "Yemeği ocaktan aldıktan sonra yoğurtla buluşturun.",
                        "Ilık veya sıcak servis edin."
                    }
                },

                // 12. KATIKLI ÇORBA
                new Lezzet
                {
                    Id = 12,
                    Baslik = "Katıklı Çorba",
                    Aciklama = "Ayran, mısır ve bulgur yarmasıyla hazırlanan, yörede özellikle soğuk tüketilen geleneksel çorbadır.",
                    Kategori = "Çorba",
                    ResimUrl = "/images/katikli-corba.jpg",

                    Malzemeler = new List<string>
                    {
                        "1 su bardağı aşurelik buğday veya yarma",
                        "Yarım su bardağı haşlanmış mısır",
                        "2 su bardağı yoğurt",
                        "1 su bardağı su",
                        "Tuz",
                        "İsteğe bağlı nane"
                    },

                    Yapilis = new List<string>
                    {
                        "Buğdayı yumuşayana kadar haşlayın.",
                        "Haşlanmış mısırı ekleyin.",
                        "Yoğurdu ayrı bir kapta pürüzsüz olana kadar çırpın.",
                        "Yoğurdu suyla karıştırarak ayran kıvamına getirin.",
                        "Haşlanmış malzemeleri soğumaya bırakın.",
                        "Soğuyan karışımı yoğurtlu karışıma ekleyin.",
                        "Tuzunu ayarlayıp karıştırın.",
                        "Soğuk olarak servis edin."
                    }
                },

                // 13. GÜMÜŞHANE KETESİ
                new Lezzet
                {
                    Id = 13,
                    Baslik = "Gümüşhane Ketesi",
                    Aciklama = "Gül şeklinde hazırlanarak fırınlanan, günün her öğününde tüketilebilen sevilen geleneksel hamur işidir.",
                    Kategori = "Hamur İşi",
                    ResimUrl = "/images/kete.jpg",

                    Malzemeler = new List<string>
                    {
                        "4 su bardağı un",
                        "1 su bardağı ılık süt",
                        "Yarım su bardağı sıvı yağ",
                        "1 paket kuru maya",
                        "1 tatlı kaşığı şeker",
                        "1 çay kaşığı tuz",
                        "100 gram tereyağı",
                        "2 yemek kaşığı un",
                        "1 adet yumurta sarısı"
                    },

                    Yapilis = new List<string>
                    {
                        "Ilık süt, maya ve şekeri karıştırıp mayanın aktifleşmesini bekleyin.",
                        "Un, tuz ve sıvı yağı ekleyerek yumuşak bir hamur yoğurun.",
                        "Hamuru üzerini kapatarak mayalanmaya bırakın.",
                        "Ayrı bir tavada tereyağını eritip unu kavurarak iç harcı hazırlayın.",
                        "Mayalanan hamurdan bezeler oluşturun.",
                        "Bezeleri açıp iç harcı yerleştirin.",
                        "Hamura istediğiniz kete şeklini verin.",
                        "Üzerine yumurta sarısı sürün.",
                        "Önceden ısıtılmış 180 derece fırında üzeri kızarana kadar pişirin."
                    }
                }
            };

            return View(lezzetler);
        }
    }
}
