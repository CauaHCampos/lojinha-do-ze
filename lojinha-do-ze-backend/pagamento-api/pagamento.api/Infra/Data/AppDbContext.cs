using Microsoft.EntityFrameworkCore;
using pagamento.api.Domain.Entities;
using pagamento.api.Infra.Data.Configurations;

namespace pagamento.api.Infra.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<PagamentoEntity> Pagamentos { get; set; } = null!;
        public DbSet<PedidoReadEntity> Pedidos { get; set; } = null!;
        public DbSet<PedidoItemReadEntity> PedidoItens { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new PagamentoEntityConfiguration());
            modelBuilder.ApplyConfiguration(new PedidoReadEntityConfiguration());
            modelBuilder.ApplyConfiguration(new PedidoItemReadEntityConfiguration());
        }
    }
}
