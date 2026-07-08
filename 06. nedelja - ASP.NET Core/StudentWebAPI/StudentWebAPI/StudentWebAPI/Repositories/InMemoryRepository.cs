using StudentWebAPI.Modeli;

namespace StudentWebAPI.Repositories
{
    public class InMemoryRepository : IStudentRepository
    {
        List<Student> studenti = new List<Student>();

        public void DodajStudenta(Student s)
        {
            studenti.Add(s);
        }

        public void ObrisiStudenta(int id)
        {
            throw new NotImplementedException();
        }

        public List<Student> VratiStudente()
        {
            return studenti;
        }
    }
}
