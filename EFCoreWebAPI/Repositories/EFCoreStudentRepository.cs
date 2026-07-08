using EFCoreWebAPI.Data;
using EFCoreWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreWebAPI.Repositories
{
    public class EFCoreStudentRepository : IStudentRepository
    {
        public void DodajPolaganjeIspita(int studentId, int predmetId, string rok, DateTime dateTime, int ocena)
        {
            StudentDbContext studentDbContext = new StudentDbContext();
            var student = studentDbContext.Students.FirstOrDefault(s => s.Id == studentId);
            var predmet = studentDbContext.Predmeti.FirstOrDefault(p => p.Id == predmetId);

            if (student == null)
                throw new Exception("Student nije pronađen");

            if (predmet == null)
                throw new Exception("Predmet nije pronađen");

            PolaganjeIspita polaganjeIspita = new PolaganjeIspita
            {
                Datum = dateTime,
                Ocena = ocena,
                Rok = rok,
                StudentId = studentId,
                PredmetId = predmetId
            };

            studentDbContext.PolaganjaIspita.Add(polaganjeIspita);
            studentDbContext.SaveChanges();
        }

        public void DodajStudenta(Student student)
        {
            StudentDbContext studentDbContext = new StudentDbContext();

            studentDbContext.Students.Add(student);
            studentDbContext.SaveChanges();
        }

        public void IzmeniStudenta(int id, Student s)
        {
            StudentDbContext studentDbContext = new StudentDbContext();

            var studentUBazi = studentDbContext.Students.FirstOrDefault(s => s.Id == id);

            if (studentUBazi == null)
                throw new Exception("Student nije pronađen");

            studentUBazi.Ime = s.Ime;
            studentUBazi.Prezime = s.Prezime;
            studentUBazi.Indeks = s.Indeks;

            studentDbContext.Students.Update(studentUBazi);
            studentDbContext.SaveChanges();
        }

        public void ObrisiStudenta(int id)
        {
            StudentDbContext studentDbContext = new StudentDbContext();

            var studentUBazi = studentDbContext.Students.FirstOrDefault(s => s.Id == id);

            if (studentUBazi == null)
                throw new Exception("Student nije pronađen");

            studentDbContext.Students.Remove(studentUBazi);
            studentDbContext.SaveChanges();
        }

        public List<PolaganjeIspita> VratiPolaganjaIspita()
        {
            StudentDbContext studentDbContext = new StudentDbContext();
           
            var polaganjaIspita = studentDbContext.PolaganjaIspita
                                                  .Include(x => x.Student)
                                                  .Include(x => x.Predmet)
                                                  .ToList();

            foreach (var pi in polaganjaIspita)
            {
                pi.Predmet.PolaganjaIspita = null;
                pi.Student.PolaganjaIspita = null;
            }

            return polaganjaIspita;
        }

        public Student VratiStudenta(int id)
        {
            StudentDbContext studentDbContext = new StudentDbContext();

            var student = studentDbContext.Students.FirstOrDefault(s => s.Id == id);

            return student;
        }

        public List<Student> VratiStudente()
        {
            StudentDbContext studentDbContext = new StudentDbContext();

            var students = studentDbContext.Students.ToList();

            return students;
        }
    }
}
