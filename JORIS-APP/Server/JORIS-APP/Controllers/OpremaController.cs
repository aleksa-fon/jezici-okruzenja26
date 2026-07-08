using JORIS_APP.Models;
using JORIS_APP.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace JORIS_APP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OpremaController : ControllerBase
    {
        private IOpremaRepository opremaRepository;
        public OpremaController(IOpremaRepository opremaRepository) {
            this.opremaRepository = opremaRepository;
        }

        [HttpGet("vrati-sve")]
        public List<Oprema> VratiSvuOpremu()
        {
            return opremaRepository.VratiSvuOpremu();
        }

        [HttpGet("vrati-filtrirano/{searchNaziv}/{searchTip}/{searchDatum}")]
        public List<Oprema> FiltrirajOpremu(string searchNaziv, string searchTip, DateTime searchDatum)
        {
            return opremaRepository.FiltrirajOpremu(searchNaziv, searchTip, searchDatum);
        }

        [HttpPost("dodaj-opremu")]
        public IActionResult DodajOpremu([FromBody] Oprema oprema)
        {
            try
            {
                opremaRepository.DodajNovuOpremu(oprema);
                return Created();
            }
            catch(Exception e){
                return BadRequest($"Greska pri dodavanju opreme: {e.Message}");
            }
        }

        [HttpPut("zaduzi-opremu/{serijskiBroj}")]
        public IActionResult ZaduziOpremu(int serijskiBroj)
        {
            try
            {
                opremaRepository.ZaduziOpremu(serijskiBroj);
                return NoContent();
            }
            catch (Exception e)
            {
                return BadRequest($"Greska pri zaduzivanju opreme: {e.Message}");
            }
        }
    }
}
