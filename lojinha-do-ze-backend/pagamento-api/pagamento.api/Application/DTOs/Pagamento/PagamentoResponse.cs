using System;

namespace pagamento.api.Application.DTOs.Pagamento
{
    public class PagamentoResponse
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public decimal Valor { get; set; }
        public string StatusPagamento { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }

        public PagamentoResponse(int id, int pedidoId, decimal valor, string statusPagamento, DateTime criadoEm)
        {
            Id = id;
            PedidoId = pedidoId;
            Valor = valor;
            StatusPagamento = statusPagamento;
            CriadoEm = criadoEm;
        }

        public PagamentoResponse() { }
    }
}
