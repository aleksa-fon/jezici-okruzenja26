namespace EFCoreWebAPI.Models
{
    public class Predmet
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public int GodinaStudija { get; set; }

        public List<PolaganjeIspita> PolaganjaIspita { get; set; } = [];
    }
}
