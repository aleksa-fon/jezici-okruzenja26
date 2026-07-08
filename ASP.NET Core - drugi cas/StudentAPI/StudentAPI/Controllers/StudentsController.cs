using Microsoft.AspNetCore.Mvc;
using StudentAPI.Modeli;
using StudentAPI.Repositories;

namespace StudentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private IStudentRepository studentRepository;

        public StudentsController(IStudentRepository studentRepository)
        {
            this.studentRepository = studentRepository;
        }

        [HttpGet("vrati-studente")]
        public List<Student> VratiStudente()
        {
            return studentRepository.VratiStudente();
        }

        [HttpPost("dodaj-studenta")]
        public void DodajStudenta([FromBody] Student student)
        {
            studentRepository.DodajStudenta(student);
        }

        [HttpGet("vrati-studenta/{identifikator}")]
        public IActionResult VratiStudenta(int identifikator)
        {
            return Ok(studentRepository.VratiStudenta(identifikator));
        }

        [HttpDelete("obrisi-studenta/{identifikator}")]
        public IActionResult ObrisiStudenta(int identifikator)
        {
            studentRepository.ObrisiStudenta(identifikator);
            return Ok();
        }

        [HttpPut("izmeni-studenta/{identifikator}")]
        public void IzmeniStudenta(int identifikator, [FromBody] Student student)
        {
            studentRepository.IzmeniStudenta(identifikator, student);
        }

        //[HttpGet("filtriraj-studenta/{searchIme}/{searchPrezime}")]
        //public List<Student> FiltrirajStudenta(string searchIme, string searchPrezime)
        //{
        //    return studentRepository.FiltrirajStudenta(searchIme, searchPrezime);
        //}
    }
}
