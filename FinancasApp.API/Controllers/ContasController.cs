using FinancasApp.API.Dtos.Requests;
using FinancasApp.API.Dtos.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinancasApp.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ContasController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] ContaRequest contaRequest)
        {
            return Ok();
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchAsync(Guid id, [FromBody] ContaRequest contaRequest)
        {
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            return Ok();
        }
        [HttpGet]
        [ProducesResponseType(typeof(List<ContaResponse>), 200)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] DateOnly dateMin,
            [FromQuery] DateOnly dataMax,
            [FromQuery] int pagina = 1,
            [FromQuery] int quantidade = 10
            )
        {
            return Ok();
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ContaResponse), 200)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            return Ok();
        }
    }
}
