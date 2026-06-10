using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using pagamento.api.Domain.Entities;

namespace pagamento.api.Infra.Data.Configurations
{
    public class PagamentoEntityConfiguration : IEntityTypeConfiguration<PagamentoEntity>
    {
        public void Configure(EntityTypeBuilder<PagamentoEntity> builder)
        {
            builder.ToTable("pagamentos");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id");

            builder.Property(e => e.PedidoId)
                .HasColumnName("pedido_id")
                .IsRequired();

            builder.Property(e => e.Valor)
                .HasColumnName("valor")
                .HasColumnType("numeric(12, 2)")
                .IsRequired();

            builder.Property(e => e.StatusPagamento)
                .HasColumnName("status_pagamento")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(e => e.CriadoEm)
                .HasColumnName("criado_em")
                .ValueGeneratedOnAdd();
        }
    }
}
