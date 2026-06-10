using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using pagamento.api.Domain.Entities;

namespace pagamento.api.Infra.Data.Configurations
{
    public class PedidoReadEntityConfiguration : IEntityTypeConfiguration<PedidoReadEntity>
    {
        public void Configure(EntityTypeBuilder<PedidoReadEntity> builder)
        {
            builder.ToTable("pedidos");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id");

            builder.Property(e => e.ValorTotal)
                .HasColumnName("valor_total")
                .HasColumnType("numeric(12, 2)")
                .IsRequired();

            builder.HasMany(e => e.Itens)
                .WithOne()
                .HasForeignKey(i => i.PedidoId);
        }
    }

    public class PedidoItemReadEntityConfiguration : IEntityTypeConfiguration<PedidoItemReadEntity>
    {
        public void Configure(EntityTypeBuilder<PedidoItemReadEntity> builder)
        {
            builder.ToTable("pedido_itens");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id");

            builder.Property(e => e.PedidoId)
                .HasColumnName("pedido_id")
                .IsRequired();

            builder.Property(e => e.ProdutoId)
                .HasColumnName("produto_id")
                .IsRequired();

            builder.Property(e => e.Quantidade)
                .HasColumnName("quantidade")
                .IsRequired();

            builder.Property(e => e.PrecoUnitario)
                .HasColumnName("preco_unitario")
                .HasColumnType("numeric(12, 2)")
                .IsRequired();
        }
    }
}
