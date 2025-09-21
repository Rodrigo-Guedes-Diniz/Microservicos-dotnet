using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using VendasService.Dominio.DTO;
using VendasService.Dominio.Entidades;
using VendasService.Dominio.Interfaces;

namespace VendasService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendaController : ControllerBase
    {
        private readonly IVendaRepositorio _vendaRepositorio;

        public VendaController(IVendaRepositorio vendaRepositorio)
        {
            _vendaRepositorio = vendaRepositorio;
        }

        // POST: api/venda
        [HttpPost]
        public async Task<IActionResult> CriarVenda([FromBody] VendaDTO dto)
        {
            if (dto == null) return BadRequest("Dados da venda não informados.");

            // Mapeia o DTO para Entidade
            var venda = new Venda
            {
                ProdutoId = dto.ProdutoId,
                Quantidade = dto.Quantidade,
                DataCriacao = DateTime.UtcNow,
                Status = "Pendente"
            };

            var vendaCriada = await _vendaRepositorio.CriarVendaAsync(venda);
            return Ok(vendaCriada);
        }

        // GET: api/venda/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> ObterVenda(int id)
        {
            var venda = await _vendaRepositorio.ObterVendaAsync(id);
            if (venda == null) return NotFound($"Venda com ID {id} não encontrada.");
            return Ok(venda);
        }

        // GET: api/venda
        [HttpGet]
        public async Task<IActionResult> ListarVendas()
        {
            var vendas = await _vendaRepositorio.ListaVendaAsync();
            return Ok(vendas);
        }
    }
}
