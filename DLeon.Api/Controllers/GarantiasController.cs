using DLeon.Data.Models;
using DLeon.Services;
using Microsoft.AspNetCore.Mvc;

namespace DLeon.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GarantiasController(GarantiasServices garantiasService) : ControllerBase
    {
        [HttpGet]
        public async Task<List<Garantias>> Get()
        {
            var garantiasResult = await garantiasService.GetList(g => true);
            return garantiasResult.Value;
        }

        [HttpGet("{garantiaId}")]
        public async Task<IActionResult?> Get(int garantiaId)
        {
            var garantia = await garantiasService.Buscar(garantiaId);
            return Ok(garantia.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Garantias garantia)
        {
            var garantiaResult = await garantiasService.Guardar(garantia);
            return Created();
        }

        [HttpPut("{garantiaId}")]
        public async Task<IActionResult> Put(int garantiaId, [FromBody] Garantias garantia)
        {
            var garantiaResult = await garantiasService.Modificar(garantia);
            return Ok(garantia);
        }

        [HttpDelete("{garantiaId}")]
        public async Task<IActionResult> Delete(int garantiaId)
        {
            var eliminado = await garantiasService.Eliminar(garantiaId);
            return NoContent();
        }
    }
}
