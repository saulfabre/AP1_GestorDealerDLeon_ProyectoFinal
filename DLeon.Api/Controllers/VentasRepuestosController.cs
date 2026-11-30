using DLeon.Data.Models;
using DLeon.Services;
using Microsoft.AspNetCore.Mvc;

namespace DLeon.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentasRepuestosController(VentasRepuestosServices ventasRepuestosService) : ControllerBase
    {
        [HttpGet]
        public async Task<List<VentasRepuestos>> Get()
        {
            var ventasResult = await ventasRepuestosService.GetList(v => true);
            return ventasResult.Value;
        }

        [HttpGet("{ventaId}")]
        public async Task<IActionResult?> Get(int ventaId)
        {
            var venta = await ventasRepuestosService.Buscar(ventaId);
            return Ok(venta.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] VentasRepuestos venta)
        {
            var ventaResult = await ventasRepuestosService.Guardar(venta);
            return Created();
        }

        [HttpPut("{ventaId}")]
        public async Task<IActionResult> Put(int ventaId, [FromBody] VentasRepuestos venta)
        {
            var ventaResult = await ventasRepuestosService.Modificar(venta);
            return Ok(venta);
        }

        [HttpDelete("{ventaId}")]
        public async Task<IActionResult> Delete(int ventaId)
        {
            var eliminado = await ventasRepuestosService.Eliminar(ventaId);
            return NoContent();
        }
    }
}
