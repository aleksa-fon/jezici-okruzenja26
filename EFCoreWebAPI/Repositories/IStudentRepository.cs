using EFCoreWebAPI.Models;

namespace EFCoreWebAPI.Repositories
{
    public interface IStudentRepository
    {
        List<Student> VratiStudente();
        Student VratiStudenta(int id);
        void DodajStudenta(Student student);
        void IzmeniStudenta(int id, Student student);
        void ObrisiStudenta(int id);
        void DodajPolaganjeIspita(int studentId, int predmetId, string rok, DateTime dateTime, int ocena);
        List<PolaganjeIspita> VratiPolaganjaIspita();
    }
}
