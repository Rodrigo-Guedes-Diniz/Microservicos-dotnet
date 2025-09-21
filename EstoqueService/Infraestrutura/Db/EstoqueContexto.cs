using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EstoqueService.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

namespace EstoqueService.Infraestrutura.Db
{
    public class EstoqueContexto : DbContext
    {
        public EstoqueContexto(DbContextOptions<EstoqueContexto> options) : base(options) { }
        public DbSet<Produto> Produtos { get; set; }
    }
}