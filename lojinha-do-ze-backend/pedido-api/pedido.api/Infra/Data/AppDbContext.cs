using Microsoft.EntityFrameworkCore;
using pedido.api.Domain.Entities;
using pedido.api.Infra.Data.Configurations;

namespace pedido.api.Infra.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<PedidoEntity> Pedidos { get; set; } = null!;
        public DbSet<PedidoItemEntity> PedidoItens { get; set; } = null!;
        public DbSet<ProdutoReadEntity> Produtos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new PedidoEntityConfiguration());
            modelBuilder.ApplyConfiguration(new PedidoItemEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ProdutoReadEntityConfiguration());
        }
    }
}
