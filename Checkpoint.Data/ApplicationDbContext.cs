using Microsoft.EntityFrameworkCore;
using Checkpoint.Models; 

namespace Checkpoint.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<RM98184_Fornecedor> Fornecedores { get; set; }
        public DbSet<RM98184_Produto> Produtos { get; set; }
        public DbSet<RM98184_Pedido> Pedidos { get; set; }
    }
}
