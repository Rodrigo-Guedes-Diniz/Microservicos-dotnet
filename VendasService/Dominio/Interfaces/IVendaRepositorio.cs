using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VendasService.Dominio.Entidades;

namespace VendasService.Dominio.Interfaces
{
    public interface IVendaRepositorio
    {
        Task<Venda> CriarVendaAsync(Venda venda);
        Task<Venda?> ObterVendaAsync(int id);
        Task<IEnumerable<Venda>> ListaVendaAsync();
    }
}