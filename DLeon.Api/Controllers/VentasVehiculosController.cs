using DLeon.Data.Models;
using DLeon.Services;
using Microsoft.AspNetCore.Mvc;

namespace DLeon.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentasVehiculosController(VentasVehiculosServices ventasVehiculosService) : ControllerBase
    {
        [HttpGet]
        public async Task<List<VentasVehiculos>> Get()
        {
            var ventasResult = await ventasVehiculosService.GetList(v => true);
            return ventasResult.Value;
        }

        [HttpGet("{ventaId}")]
        public async Task<IActionResult?> Get(int ventaId)
        {
            var venta = await ventasVehiculosService.Buscar(ventaId);
            return Ok(venta.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] VentasVehiculos venta)
        {
            var ventaResult = await ventasVehiculosService.Guardar(venta);
            return Created();
        }

        [HttpPut("{ventaId}")]
        public async Task<IActionResult> Put(int ventaId, [FromBody] VentasVehiculos venta)
        {
            var ventaResult = await ventasVehiculosService.Guardar(venta);
            return Ok(venta);
        }

        [HttpDelete("{ventaId}")]
        public async Task<IActionResult> Delete(int ventaId)
        {
            var eliminado = await ventasVehiculosService.Eliminar(ventaId);
            return NoContent();
        }
    }
}
