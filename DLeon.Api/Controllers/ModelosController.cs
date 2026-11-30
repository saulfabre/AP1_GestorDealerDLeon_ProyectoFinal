using DLeon.Data.Models;
using DLeon.Services;
using Microsoft.AspNetCore.Mvc;

namespace DLeon.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModelosController(ModelosServices modelosService) : ControllerBase
    {
        [HttpGet]
        public async Task<List<Modelos>> Get()
        {
            var modelosResult = await modelosService.GetList(m => true);
            return modelosResult.Value;
        }

        [HttpGet("{modeloId}")]
        public async Task<IActionResult?> Get(int modeloId)
        {
            var modelo = await modelosService.Buscar(modeloId);
            return Ok(modelo.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Modelos modelo)
        {
            var modeloResult = await modelosService.Guardar(modelo);
            return Created();
        }

        [HttpPut("{modeloId}")]
        public async Task<IActionResult> Put(int modeloId, [FromBody] Modelos modelo)
        {
            var modeloResult = await modelosService.Modificar(modelo);
            return Ok(modelo);
        }

        [HttpDelete("{modeloId}")]
        public async Task<IActionResult> Delete(int modeloId)
        {
            var eliminado = await modelosService.Eliminar(modeloId);
            return NoContent();
        }
    }
}
