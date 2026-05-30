using FinancasApp.API.Dtos.Requests;
using FinancasApp.API.Dtos.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinancasApp.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CategoriaRequest categoriaRequest)
        {
            return Ok();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchAsync(Guid id, [FromBody] CategoriaRequest categoriaRequest)
        {
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            return Ok();
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<CategoriaResponse>),200)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] DateOnly dataMin, 
            [FromQuery]DateOnly dataMax,
            [FromQuery] int pagina =1,
            [FromQuery] int quantidade =10)
        {
            return Ok();
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CategoriaResponse), 200)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            return Ok();
        }
    }
}
