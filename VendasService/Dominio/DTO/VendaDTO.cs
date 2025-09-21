using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VendasService.Dominio.DTO
{
    public class VendaDTO
    {
        public string ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }
}