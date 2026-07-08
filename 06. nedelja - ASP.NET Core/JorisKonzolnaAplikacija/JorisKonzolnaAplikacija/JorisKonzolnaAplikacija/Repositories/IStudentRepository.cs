using JorisKonzolnaAplikacija.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JorisKonzolnaAplikacija.Repositories
{
    public interface IStudentRepository
    {
        void DodajStudenta(Student student);
        List<Student> VratiStudente();
    }
}
