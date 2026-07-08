namespace EFCoreWebAPI.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Indeks { get; set; }

        public List<PolaganjeIspita> PolaganjaIspita { get; set; } = [];
    }
}
