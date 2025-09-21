using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EstoqueService.Dominio.Entidades;
using EstoqueService.Dominio.Interfaces;
using EstoqueService.Infraestrutura.Db;
using Microsoft.EntityFrameworkCore;

namespace EstoqueService.Infraestrutura.Servicos
{
    public class ProdutoRepositorio : IProdutoRepositorio
    {
        private readonly EstoqueContexto _context;

        public ProdutoRepositorio(EstoqueContexto context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Produto>> ObterTodosAsync()
        {
            return await _context.Produtos.ToListAsync();
        }

        public async Task<Produto> ObterPorIdAsync(int id)
        {
            return await _context.Produtos.FindAsync(id);
        }

        public async Task AdicionarAsync(Produto produto)
        {
            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Produto produto)
        {
            _context.Entry(produto).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarEstoqueAsync(int id, int quantidade) {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto != null)
            {
                produto.QtdEstoque = quantidade;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExisteAsync(int id) {
            return await _context.Produtos.AnyAsync(e => e.Id == id);
        }
        
    }
}