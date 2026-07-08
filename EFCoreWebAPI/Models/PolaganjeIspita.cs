namespace EFCoreWebAPI.Models
{
    public class PolaganjeIspita
    {
        public int Id { get; set; }
        public DateTime Datum { get; set; }
        public int Ocena { get; set; }
        public string Rok { get; set; }

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public int PredmetId { get; set; }
        public Predmet? Predmet { get; set; }
    }
}
