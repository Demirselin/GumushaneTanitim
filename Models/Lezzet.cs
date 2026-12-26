
namespace GumushaneTanitim.Models
{
    public class Lezzet
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public string Kategori { get; set; } = "";
        public string ResimUrl { get; set; } = "";

        public List<string> Malzemeler { get; set; } = new();
        public List<string> Yapilis { get; set; } = new();
    }
}
