using DLeon.Data.Models;
using DLeon.Services;
using Microsoft.AspNetCore.Mvc;

namespace DLeon.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProveedoresController(ProveedoresServices proveedoresService) : ControllerBase
    {
        [HttpGet]
        public async Task<List<Proveedores>> Get()
        {
            var proveedoresResult = await proveedoresService.GetList(p => true);
            return proveedoresResult.Value;
        }

        [HttpGet("{proveedorId}")]
        public async Task<IActionResult?> Get(int proveedorId)
        {
            var proveedor = await proveedoresService.Buscar(proveedorId);
            return Ok(proveedor.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Proveedores proveedor)
        {
            var proveedorResult = await proveedoresService.Guardar(proveedor);
            return Created();
        }

        [HttpPut("{proveedorId}")]
        public async Task<IActionResult> Put(int proveedorId, [FromBody] Proveedores proveedor)
        {
            var proveedorResult = await proveedoresService.Modificar(proveedor);
            return Ok(proveedor);
        }

        [HttpDelete("{proveedorId}")]
        public async Task<IActionResult> Delete(int proveedorId)
        {
            var eliminado = await proveedoresService.Eliminar(proveedorId);
            return NoContent();
        }
    }
}
