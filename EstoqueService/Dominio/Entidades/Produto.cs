using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace EstoqueService.Dominio.Entidades
{
    public class Produto
    {
        // Adicionar notação de PK depois
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Nome { get; set; } = string.Empty;
        [Required]
        [StringLength(150)]
        public string Descricao { get; set; } = string.Empty;
        [Required]
        public decimal Preco { get; set; }
        public int QtdEstoque { get; set; }
    }
}