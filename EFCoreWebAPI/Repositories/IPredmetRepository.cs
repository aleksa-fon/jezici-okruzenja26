using EFCoreWebAPI.Models;

namespace EFCoreWebAPI.Repositories
{
    public interface IPredmetRepository
    {
        List<Predmet> VratiPredmete();
        Predmet VratiPredmet(int id);
        void DodajPredmet(Predmet student);
        void IzmeniPredmet(int id, Predmet student);
        void ObrisiPredmet(int id);
    }
}
