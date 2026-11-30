using DLeon.Data.Models;
using DLeon.Services;
using Microsoft.AspNetCore.Mvc;

namespace DLeon.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SegurosController(SegurosServices segurosService) : ControllerBase
    {
        [HttpGet]
        public async Task<List<Seguros>> Get()
        {
            var segurosResult = await segurosService.GetList(s => true);
            return segurosResult.Value;
        }

        [HttpGet("{seguroId}")]
        public async Task<IActionResult?> Get(int seguroId)
        {
            var seguro = await segurosService.Buscar(seguroId);
            return Ok(seguro.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Seguros seguro)
        {
            var seguroResult = await segurosService.Guardar(seguro);
            return Created();
        }

        [HttpPut("{seguroId}")]
        public async Task<IActionResult> Put(int seguroId, [FromBody] Seguros seguro)
        {
            var seguroResult = await segurosService.Modificar(seguro);
            return Ok(seguro);
        }

        [HttpDelete("{seguroId}")]
        public async Task<IActionResult> Delete(int seguroId)
        {
            var eliminado = await segurosService.Eliminar(seguroId);
            return NoContent();
        }
    }
}
