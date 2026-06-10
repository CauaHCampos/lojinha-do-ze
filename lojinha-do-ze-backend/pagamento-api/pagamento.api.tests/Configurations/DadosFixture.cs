using System.Collections.Generic;
using pagamento.api.Application.DTOs.Pagamento;
using pagamento.api.Domain.Entities;

namespace pagamento.api.tests.Configurations
{
    public static class DadosFixture
    {
        public static List<PagamentoEntity> GerarLista_PagamentoEntity()
        {
            return new List<PagamentoEntity>
            {
                new PagamentoEntity(1, 150.00m, "APROVADO"),
                new PagamentoEntity(2, 200.00m, "APROVADO"),
                new PagamentoEntity(3, 0.00m, "RECUSADO")
            };
        }

        public static List<PedidoReadEntity> GerarLista_PedidoReadEntity()
        {
            var p4 = new PedidoReadEntity(4, 350.00m, new List<PedidoItemReadEntity>
            {
                new PedidoItemReadEntity(1, 4, 1, 2, 150.00m),
                new PedidoItemReadEntity(2, 4, 2, 1, 50.00m)
            });
            var p5 = new PedidoReadEntity(5, -10.00m, new List<PedidoItemReadEntity>()); // Pedido com valor inválido
            return new List<PedidoReadEntity> { p4, p5 };
        }

        public static ProcessarPagamentoRequest ObterProcessarPagamentoRequestValido()
        {
            return new ProcessarPagamentoRequest
            {
                PedidoId = 4
            };
        }

        public static ProcessarPagamentoRequest ObterProcessarPagamentoRequestInvalido()
        {
            return new ProcessarPagamentoRequest
            {
                PedidoId = 5
            };
        }
    }
}
