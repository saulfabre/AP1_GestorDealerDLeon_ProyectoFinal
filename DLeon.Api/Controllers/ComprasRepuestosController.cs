using DLeon.Data.Models;
using DLeon.Services;
using Microsoft.AspNetCore.Mvc;

namespace DLeon.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComprasRepuestosController(ComprasRepuestosServices comprasRepuestosService) : ControllerBase
    {
        [HttpGet]
        public async Task<List<ComprasRepuestos>> Get()
        {
            var comprasResult = await comprasRepuestosService.GetList(c => true);
            return comprasResult.Value;
        }

        [HttpGet("{compraId}")]
        public async Task<IActionResult?> Get(int compraId)
        {
            var compra = await comprasRepuestosService.Buscar(compraId);
            return Ok(compra.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ComprasRepuestos compra)
        {
            var compraResult = await comprasRepuestosService.Guardar(compra);
            return Created();
        }

        [HttpPut("{compraId}")]
        public async Task<IActionResult> Put(int compraId, [FromBody] ComprasRepuestos compra)
        {
            var compraResult = await comprasRepuestosService.Modificar(compra);
            return Ok(compra);
        }

        [HttpDelete("{compraId}")]
        public async Task<IActionResult> Delete(int compraId)
        {
            var eliminado = await comprasRepuestosService.Eliminar(compraId);
            return NoContent();
        }
    }
}
