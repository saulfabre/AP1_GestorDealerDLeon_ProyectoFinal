using DLeon.Data.Models;
using DLeon.Services;
using Microsoft.AspNetCore.Mvc;

namespace DLeon.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController(ClientesServices clientesService) : ControllerBase
    {
        [HttpGet]
        public async Task<List<Clientes>> Get()
        {
            var clientesResult = await clientesService.GetList(c => true);
            return clientesResult.Value;
        }

        [HttpGet("{clienteId}")]
        public async Task<IActionResult?> Get(int clienteId)
        {
            var cliente = await clientesService.Buscar(clienteId);
            return Ok(cliente.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Clientes cliente)
        {
            var clienteResult = await clientesService.Guardar(cliente);
            return Created();
        }

        [HttpPut("{clienteId}")]
        public async Task<IActionResult> Put(int clienteId, [FromBody] Clientes cliente)
        {
            var clienteResult = await clientesService.Modificar(cliente);
            return Ok(cliente);
        }

        [HttpDelete("{clienteId}")]
        public async Task<IActionResult> Delete(int clienteId)
        {
            var eliminado = await clientesService.Eliminar(clienteId);
            return NoContent();
        }
    }
}
