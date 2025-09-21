using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using VendasService.Dominio.Entidades;
using VendasService.Dominio.Interfaces;
using VendasService.Infraestrutura.Db;

namespace VendasService.Infraestrutura.Servicos
{
    public class VendaRepositorio : IVendaRepositorio
    {
        private readonly VendaContexto _contexto;

        public VendaRepositorio(VendaContexto contexto)
        {
            _contexto = contexto;
        }

        public async Task<Venda> CriarVendaAsync(Venda venda)
        {
            _contexto.Vendas.Add(venda);
            await _contexto.SaveChangesAsync();
            return venda;
        }

        public async Task<Venda?> ObterVendaAsync(int id)
        {
            return await _contexto.Vendas.FindAsync(id);
        }

        public async Task<IEnumerable<Venda>> ListaVendaAsync()
        {
            return await _contexto.Vendas.ToListAsync();
        }
    }
}
