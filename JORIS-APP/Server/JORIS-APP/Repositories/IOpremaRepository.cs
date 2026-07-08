using JORIS_APP.Models;

namespace JORIS_APP.Repositories
{
    public interface IOpremaRepository
    {
        List<Oprema> VratiSvuOpremu();
        void DodajNovuOpremu(Oprema oprema);
        void ZaduziOpremu(int serijskiBroj);
        List<Oprema> FiltrirajOpremu(string naziv, string tipOpreme, DateTime datumZaduzivanja);
    }
}
