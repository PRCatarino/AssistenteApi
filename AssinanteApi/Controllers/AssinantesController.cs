using Microsoft.AspNetCore.Mvc;
using AssinanteApi.DTOs;
using AssinanteApi.Services;

namespace AssinanteApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssinanteController(AssinanteService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> BuscaTodos()
        {
            var assinantes = await service.BuscaTodosAssinante();
            return Ok(assinantes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscaPorId(int id)
        {
            var assinantes = await service.BuscaAssinante(id);
            return Ok(assinantes);
        }

        [HttpPost]
        public async Task<IActionResult> Cria([FromBody] AssinanteRequest req)
        {
            var assinantes = await service.CriaAssinante(req);
            return CreatedAtAction(nameof(BuscaPorId), new { id = assinantes.Id }, assinantes);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualiza(int id, [FromBody] AssinanteRequest req)
        {
            var assinantes = await service.AtualizaAssinante(id, req);
            return Ok(assinantes);
        }

        [HttpPatch("{id}/desativar")]
        public async Task<IActionResult> Desativa(int id)
        {
            await service.DesativaAssinante(id);
            return Ok(new { message = "Assinante desativado com sucesso." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleta(int id)
        {
            await service.DeletaAssinante(id);
            return Ok(new { message = "Assinante deletado com sucesso." });
        }
    }
}