using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using pedido.api.Domain.Entities;

namespace pedido.api.Infra.Data.Configurations
{
    public class PedidoEntityConfiguration : IEntityTypeConfiguration<PedidoEntity>
    {
        public void Configure(EntityTypeBuilder<PedidoEntity> builder)
        {
            builder.ToTable("pedidos");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id");

            builder.Property(e => e.UsuarioId)
                .HasColumnName("usuario_id")
                .IsRequired();

            builder.Property(e => e.ValorTotal)
                .HasColumnName("valor_total")
                .HasColumnType("numeric(12, 2)")
                .IsRequired();

            builder.Property(e => e.Status)
                .HasColumnName("status")
                .HasConversion<short>()
                .IsRequired();

            builder.Property(e => e.CriadoEm)
                .HasColumnName("criado_em")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.AtualizadoEm)
                .HasColumnName("atualizado_em")
                .ValueGeneratedOnAddOrUpdate();

            builder.HasMany(e => e.Itens)
                .WithOne()
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class PedidoItemEntityConfiguration : IEntityTypeConfiguration<PedidoItemEntity>
    {
        public void Configure(EntityTypeBuilder<PedidoItemEntity> builder)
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
