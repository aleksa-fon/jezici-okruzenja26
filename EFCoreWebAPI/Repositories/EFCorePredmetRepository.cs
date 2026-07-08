using EFCoreWebAPI.Data;
using EFCoreWebAPI.Models;

namespace EFCoreWebAPI.Repositories
{
    public class EFCorePredmetRepository : IPredmetRepository
    {
        public void DodajPredmet(Predmet predmet)
        {
            StudentDbContext studentDbContext = new StudentDbContext();

            studentDbContext.Predmeti.Add(predmet);
            studentDbContext.SaveChanges();
        }

        public void IzmeniPredmet(int id, Predmet p)
        {
            StudentDbContext studentDbContext = new StudentDbContext();

            var predmetUBazi = studentDbContext.Predmeti.FirstOrDefault(s => s.Id == id);

            if (predmetUBazi == null)
                throw new Exception("Predmet nije pronađen");

            predmetUBazi.Naziv = p.Naziv;
            predmetUBazi.GodinaStudija = p.GodinaStudija;

            studentDbContext.Predmeti.Update(predmetUBazi);
            studentDbContext.SaveChanges();
        }

        public void ObrisiPredmet(int id)
        {
            StudentDbContext studentDbContext = new StudentDbContext();

            var predmetUBazi = studentDbContext.Predmeti.FirstOrDefault(s => s.Id == id);

            if (predmetUBazi == null)
                throw new Exception("Predmet nije pronađen");

            studentDbContext.Predmeti.Remove(predmetUBazi);
            studentDbContext.SaveChanges();
        }

        public Predmet VratiPredmet(int id)
        {
            StudentDbContext studentDbContext = new StudentDbContext();

            var predmet = studentDbContext.Predmeti.FirstOrDefault(s => s.Id == id);

            return predmet;
        }

        public List<Predmet> VratiPredmete()
        {
            StudentDbContext studentDbContext = new StudentDbContext();

            var predmeti = studentDbContext.Predmeti.ToList();

            return predmeti;
        }
    }
}
