using Microsoft.EntityFrameworkCore;
using produto.api.Domain.Entities;
using produto.api.Infra.Data.Configurations;

namespace produto.api.Infra.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<ProdutoEntity> Produtos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new ProdutoEntityConfiguration());
        }
    }
}
