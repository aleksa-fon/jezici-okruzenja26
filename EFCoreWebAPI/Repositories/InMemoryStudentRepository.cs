using EFCoreWebAPI.Models;

namespace EFCoreWebAPI.Repositories
{
    public class InMemoryStudentRepository : IStudentRepository
    {
        public void DodajPolaganjeIspita(int studentId, int predmetId, string rok, DateTime dateTime, int ocena)
        {
            throw new NotImplementedException();
        }

        public void DodajStudenta(Student student)
        {
            throw new NotImplementedException();
        }

        public void IzmeniStudenta(int id, Student student)
        {
            throw new NotImplementedException();
        }

        public void ObrisiStudenta(int id)
        {
            throw new NotImplementedException();
        }

        public List<PolaganjeIspita> VratiPolaganjaIspita()
        {
            throw new NotImplementedException();
        }

        public Student VratiStudenta(int id)
        {
            throw new NotImplementedException();
        }

        public List<Student> VratiStudente()
        {
            throw new NotImplementedException();
        }
    }
}
