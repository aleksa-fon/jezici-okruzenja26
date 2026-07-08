namespace JORIS_APP.Models
{
    public class Oprema
    {
        public string Naziv { get; set; }
        public int SerijskiBroj { get; set; }
        public string Opis { get; set; }
        public string TipOpreme { get; set; }
        public bool DaLiJeZaduzena { get; set; } = false;
        public DateTime? ZaduzenaKada { get; set; } = null;

    }
}
