namespace EFCoreWebAPI.DTO
{
    public class PolaganjeIspitaDTO
    {
        public DateTime Datum { get; set; }
        public int Ocena { get; set; }
        public string Rok { get; set; }
        public int StudentId { get; set; }
        public int PredmetId { get; set; }
    }
}
