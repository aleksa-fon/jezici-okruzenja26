using JorisKonzolnaAplikacija.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JorisKonzolnaAplikacija.Repositories
{
    public class SQLStudentRepository : IStudentRepository
    {
        public void DodajStudenta(Student student)
        {
            //TODO: upisi u sql bazu
            throw new NotImplementedException();
        }

        public List<Student> VratiStudente()
        {
            //TODO: procitaj iz sql baze
            throw new NotImplementedException();
        }
    }
}
