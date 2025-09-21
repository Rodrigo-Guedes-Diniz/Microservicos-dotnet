using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EstoqueService.Dominio.DTO;
using EstoqueService.Dominio.Entidades;
using EstoqueService.Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoRepositorio _repo;

        public ProdutoController(IProdutoRepositorio repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
        {
            var produtos = await _repo.ObterTodosAsync();
            return Ok(produtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>> GetProduto(int id)
        {
            var produto = await _repo.ObterPorIdAsync(id);
            if (produto == null)
                return NotFound();
            return Ok(produto);
        }

        [HttpPost]
        public async Task<ActionResult> PostProduto([FromBody] ProdutoDTO dto)
        {
            var produto = new Produto
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                Preco = dto.Preco,
                QtdEstoque = dto.QtdEstoque
            };

            await _repo.AdicionarAsync(produto);
            return CreatedAtAction(nameof(GetProduto), new { id = produto.Id }, produto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduto(int id, [FromBody] ProdutoDTO dto)
        {
            if (!await _repo.ExisteAsync(id))
                return NotFound();

            var produto = new Produto
            {
                Id = id,
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                Preco = dto.Preco,
                QtdEstoque = dto.QtdEstoque
            };

            await _repo.AtualizarAsync(produto);
            return NoContent();
        }

        [HttpPatch("{id}/estoque")]
        public async Task<IActionResult> AtualizarEstoque(int id, [FromBody] int quantidade)
        {
            if (!await _repo.ExisteAsync(id))
                return NotFound();

            await _repo.AtualizarEstoqueAsync(id, quantidade);
            return NoContent();
        }
    }
}