using DLeon.Data.Models;
using DLeon.Services;
using Microsoft.AspNetCore.Mvc;

namespace DLeon.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RepuestosController(RepuestosServices repuestosService) : ControllerBase
    {
        [HttpGet]
        public async Task<List<Repuestos>> Get()
        {
            var repuestosResult = await repuestosService.GetList(r => true);
            return repuestosResult.Value;
        }

        [HttpGet("{repuestoId}")]
        public async Task<IActionResult?> Get(int repuestoId)
        {
            var repuesto = await repuestosService.Buscar(repuestoId);
            return Ok(repuesto.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Repuestos repuesto)
        {
            var repuestoResult = await repuestosService.Guardar(repuesto);
            return Created();
        }

        [HttpPut("{repuestoId}")]
        public async Task<IActionResult> Put(int repuestoId, [FromBody] Repuestos repuesto)
        {
            var repuestoResult = await repuestosService.Modificar(repuesto);
            return Ok(repuesto);
        }

        [HttpDelete("{repuestoId}")]
        public async Task<IActionResult> Delete(int repuestoId)
        {
            var eliminado = await repuestosService.Eliminar(repuestoId);
            return NoContent();
        }
    }
}
