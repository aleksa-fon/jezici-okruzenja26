using StudentAPI.Modeli;

namespace StudentAPI.Repositories
{
    public class InMemoryStudentRepository : IStudentRepository
    {
        private List<Student> studenti = new List<Student>();

        public List<Student> VratiStudente()
        {
            return studenti;
        }

        public void DodajStudenta(Student student)
        {
            if(student == null)
            {
                throw new Exception("Student ne sme biti null.");
            }

            var existingStudent = studenti.FirstOrDefault(s => s.ID == student.ID);

            if (existingStudent != null)
            {
                throw new Exception("Student sa ID " + student.ID + " već postoji.");
            }

            studenti.Add(student);
        }

        public Student VratiStudenta(int identifikator)
        {
            return studenti.FirstOrDefault(s => s.ID == identifikator);
        }

        public void ObrisiStudenta(int identifikator)
        {
            Student s = studenti.FirstOrDefault(s => s.ID == identifikator);

            if (s != null)
            {
                studenti.Remove(s);
            }
        }

        public void IzmeniStudenta(int identifikator, Student student)
        {
            Student s = studenti.FirstOrDefault(s => s.ID == identifikator);

            if (s != null)
            {
                s.Ime = student.Ime;
                s.Prezime = student.Prezime;
            }
        }

        //public List<Student> VratiStudentePoFilteru(string search)
        //{
        //    return studenti.Where(x => x.Ime.Contains(search)).ToList();
        //}
    }
}
