using System;

namespace pagamento.api.Domain.Entities
{
    public class PagamentoEntity
    {
        public int Id { get; private set; }
        public int PedidoId { get; private set; }
        public decimal Valor { get; private set; }
        public string StatusPagamento { get; private set; } = string.Empty;
        public DateTime CriadoEm { get; private set; }

        public PagamentoEntity(int pedidoId, decimal valor, string statusPagamento)
        {
            PedidoId = pedidoId;
            Valor = valor;
            StatusPagamento = statusPagamento;
            CriadoEm = DateTime.UtcNow;
        }

        private PagamentoEntity() { }
    }
}
