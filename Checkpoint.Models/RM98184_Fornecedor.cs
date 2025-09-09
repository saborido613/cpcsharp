using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Checkpoint.Models
{
    public class RM98184_Fornecedor
    {
        [Key] public int idFornecedor { get; set; }
        public string? nrCEP { get; set; }
        public string? dsEndereco { get; set; }
        public string? Estado { get; set; }
        public string? Cidade { get; set; }
    }
}
