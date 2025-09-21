using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VendasService.Dominio.Entidades
{
    public class Venda
    {
        public int Id { get; set; }
        public string ProdutoId { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pendente"; // Pendente, Confirmada, Recusada
    }
}