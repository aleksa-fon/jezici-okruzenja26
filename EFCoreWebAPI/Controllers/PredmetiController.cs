using EFCoreWebAPI.Models;
using EFCoreWebAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EFCoreWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PredmetiController : ControllerBase
    {
        public IPredmetRepository PredmetRepository { get; }

        public PredmetiController(IPredmetRepository predmetRepository)
        {
            PredmetRepository = predmetRepository;
        }

        [HttpGet]
        public IActionResult VratiPredmete()
        {
            return Ok(PredmetRepository.VratiPredmete());
        }

        [HttpGet("{id}")]
        public IActionResult VratiPredmet(int id)
        {
            var predmet = PredmetRepository.VratiPredmet(id);

            if (predmet == null)
                return NotFound();

            return Ok(predmet);
        }

        [HttpPost]
        public IActionResult DodajPredmet([FromBody] Predmet predmet)
        {
            PredmetRepository.DodajPredmet(predmet);
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult AzurirajPredmet(int id, [FromBody] Predmet p)
        {
            try
            {
                PredmetRepository.IzmeniPredmet(id, p);
                return Ok();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult ObrisiPredmet(int id)
        {
            try
            {
                PredmetRepository.ObrisiPredmet(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
