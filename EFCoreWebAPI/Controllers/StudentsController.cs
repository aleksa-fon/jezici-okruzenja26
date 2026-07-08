using EFCoreWebAPI.Data;
using EFCoreWebAPI.DTO;
using EFCoreWebAPI.Models;
using EFCoreWebAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EFCoreWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        public IStudentRepository StudentRepository { get; }

        public StudentsController(IStudentRepository studentRepository)
        {
            StudentRepository = studentRepository;
        }

        [HttpGet]
        public IActionResult VratiStudente()
        {
            return Ok(StudentRepository.VratiStudente());
        }

        [HttpGet("{id}")]
        public IActionResult VratiStudenta(int id)
        {
            var student = StudentRepository.VratiStudenta(id);
            
            if (student == null)
                return NotFound();
            
            return Ok(student);
        }

        [HttpPost]
        public IActionResult DodajStudenta([FromBody] Student student)
        {
            StudentRepository.DodajStudenta(student);
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult AzurirajStudenta(int id, [FromBody] Student s)
        {
            try
            {
                StudentRepository.IzmeniStudenta(id, s);
                return Ok();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult ObrisiStudenta(int id)
        {
            try
            {
                StudentRepository.ObrisiStudenta(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("dodaj-polaganje-ispita/{studentId}")]
        public IActionResult DodajPolaganjeIspita(int studentId, [FromBody] PolaganjeIspitaDTO dto)
        {
            StudentRepository.DodajPolaganjeIspita(studentId, dto.PredmetId, dto.Rok, dto.Datum, dto.Ocena);

            return Ok();
        }

        [HttpGet("vrati-polaganja-ispita")]
        public IActionResult VratiPolaganjaIspita()
        {
            var polaganja = StudentRepository.VratiPolaganjaIspita();

            //TODO: mapiranje na DTO
            var dto = polaganja;

            return Ok(dto);
        }
    }
}
