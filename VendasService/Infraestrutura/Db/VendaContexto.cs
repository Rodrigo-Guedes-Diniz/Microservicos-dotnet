using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using VendasService.Dominio.Entidades;

namespace VendasService.Infraestrutura.Db
{
    public class VendaContexto : DbContext
    {
        public VendaContexto(DbContextOptions<VendaContexto> options) : base(options) { }

        public DbSet<Venda> Vendas { get; set; }
    }
}