using DLeon.Data.Models;
using DLeon.Services;
using Microsoft.AspNetCore.Mvc;

namespace DLeon.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiculosController(VehiculosServices vehiculosService) : ControllerBase
    {
        [HttpGet]
        public async Task<List<Vehiculos>> Get()
        {
            var vehiculosResult = await vehiculosService.GetList(v => true);
            return vehiculosResult.Value;
        }

        [HttpGet("{vehiculoId}")]
        public async Task<IActionResult?> Get(int vehiculoId)
        {
            var vehiculo = await vehiculosService.Buscar(vehiculoId);
            return Ok(vehiculo.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Vehiculos vehiculo)
        {
            var vehiculoResult = await vehiculosService.Guardar(vehiculo);
            return Created();
        }

        [HttpPut("{vehiculoId}")]
        public async Task<IActionResult> Put(int vehiculoId, [FromBody] Vehiculos vehiculo)
        {
            var vehiculoResult = await vehiculosService.Guardar(vehiculo);
            return Ok(vehiculo);
        }

        [HttpDelete("{vehiculoId}")]
        public async Task<IActionResult> Delete(int vehiculoId)
        {
            var eliminado = await vehiculosService.Eliminar(vehiculoId);
            return NoContent();
        }
    }
}
