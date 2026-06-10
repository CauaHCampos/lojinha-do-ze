using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using pedido.api.Domain.Entities;

namespace pedido.api.Infra.Data.Configurations
{
    public class ProdutoReadEntityConfiguration : IEntityTypeConfiguration<ProdutoReadEntity>
    {
        public void Configure(EntityTypeBuilder<ProdutoReadEntity> builder)
        {
            builder.ToTable("produtos");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id");

            builder.Property(e => e.Nome)
                .HasColumnName("nome")
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(e => e.Preco)
                .HasColumnName("preco")
                .HasColumnType("numeric(12, 2)")
                .IsRequired();

            builder.Property(e => e.Ativo)
                .HasColumnName("ativo")
                .IsRequired();
        }
    }
}
