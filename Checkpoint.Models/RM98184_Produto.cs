using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Checkpoint.Models
{
    public class RM98184_Produto
    {
        [Key] 
        public int idProduto { get; set; }

        public string? nmProduto { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal preco { get; set; }
    }
}
