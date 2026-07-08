using JORIS_APP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace JORIS_APP.Repositories
{
    public class OpremaRepository : IOpremaRepository
    {
        List<Oprema> _oprema = new List<Oprema>();
        public void DodajNovuOpremu(Oprema oprema)
        {
            var opremaUListi = _oprema.FirstOrDefault(o => o.SerijskiBroj == oprema.SerijskiBroj);
            if (opremaUListi != null) throw new Exception("Oprema se nalazi u sistemu");
            if (oprema.Naziv.Length < 3 
                || oprema.Naziv.Length > 50 
                || oprema.Naziv == null) 
                throw new Exception("Duzina naziva opreme nije u intervalu ili je null");
            _oprema.Add(oprema);
        }

        public List<Oprema> FiltrirajOpremu(string naziv, string tipOpreme, DateTime datumZaduzivanja)
        {
            return _oprema.Where(o => o.Naziv.Contains(naziv) || 
                                            o.TipOpreme.Contains(tipOpreme) || 
                                            o.ZaduzenaKada == datumZaduzivanja).ToList();
        }

        public List<Oprema> VratiSvuOpremu()
        {
            return _oprema;
        }

        public void ZaduziOpremu(int serijskiBroj)
        {
            var opremaUListi = _oprema.FirstOrDefault(o => o.SerijskiBroj == serijskiBroj);
            if (opremaUListi == null) throw new Exception("Oprema ne postoji");
            if (opremaUListi.DaLiJeZaduzena == true) throw new Exception("Oprema je zaduzena");
            opremaUListi.ZaduzenaKada = DateTime.Now;
            opremaUListi.DaLiJeZaduzena = true;
        }
    }
}
