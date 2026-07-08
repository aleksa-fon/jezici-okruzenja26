using StudentWebAPI.Modeli;

namespace StudentWebAPI.Repositories
{
    public interface IStudentRepository
    {
        List<Student> VratiStudente();
        void DodajStudenta(Student s);
        void ObrisiStudenta(int id);
    }
}
