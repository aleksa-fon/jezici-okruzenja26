using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentWebAPI.Modeli;
using StudentWebAPI.Repositories;

namespace StudentWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository studentRepository;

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
        public string DodajStudenta([FromBody] Student s)
        {
            studentRepository.DodajStudenta(s);
            return "Student dodat";
        }
    }
}
