using StudentAPI.Modeli;

namespace StudentAPI.Repositories
{
    public interface IStudentRepository
    {
        List<Student> VratiStudente();
        void DodajStudenta(Student student);
        Student VratiStudenta(int identifikator);
        void ObrisiStudenta(int identifikator);
        void IzmeniStudenta(int identifikator, Student student);
    }
}
