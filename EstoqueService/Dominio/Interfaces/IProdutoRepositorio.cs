using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EstoqueService.Dominio.Entidades;

namespace EstoqueService.Dominio.Interfaces
{
    public interface IProdutoRepositorio
    {
        Task<IEnumerable<Produto>> ObterTodosAsync();
        Task<Produto?> ObterPorIdAsync(int id);
        Task AdicionarAsync(Produto produto);
        Task AtualizarAsync(Produto produto);
        Task AtualizarEstoqueAsync(int id, int quantidade);
        Task<bool> ExisteAsync(int id);
    }
}