using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using produto.api.Domain.Entities;

namespace produto.api.Infra.Data.Configurations
{
    public class ProdutoEntityConfiguration : IEntityTypeConfiguration<ProdutoEntity>
    {
        public void Configure(EntityTypeBuilder<ProdutoEntity> builder)
        {
            builder.ToTable("produtos");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id");

            builder.Property(e => e.Nome)
                .HasColumnName("nome")
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(e => e.Descricao)
                .HasColumnName("descricao");

            builder.Property(e => e.Preco)
                .HasColumnName("preco")
                .HasColumnType("numeric(12, 2)")
                .IsRequired();

            builder.Property(e => e.QuantidadeEstoque)
                .HasColumnName("quantidade_estoque")
                .HasDefaultValue(0)
                .IsRequired();

            builder.Property(e => e.Ativo)
                .HasColumnName("ativo")
                .HasDefaultValue(true)
                .IsRequired();

            builder.Property(e => e.ImagemUrl)
                .HasColumnName("imagem_url")
                .HasMaxLength(255);

            builder.Property(e => e.CriadoEm)
                .HasColumnName("criado_em")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.AtualizadoEm)
                .HasColumnName("atualizado_em")
                .ValueGeneratedOnAddOrUpdate();
        }
    }
}
