using JorisKonzolnaAplikacija.Modeli;

namespace JorisKonzolnaAplikacija.Repositories
{
    public class InMemoryRepository : IStudentRepository
    {
        List<Student> students = new List<Student>();

        public void DodajStudenta(Student student)
        {
            students.Add(student);
        }

        public List<Student> VratiStudente()
        {
            return students;
        }
    }
}
