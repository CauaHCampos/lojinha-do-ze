using System.Collections.Generic;
using pedido.api.Application.DTOs.Pedido;
using pedido.api.Domain.Entities;

namespace pedido.api.tests.Configurations
{
    public static class DadosFixture
    {
        public static List<PedidoEntity> GerarLista_PedidoEntity()
        {
            var p1 = new PedidoEntity(1, 150.00m, new List<PedidoItemEntity> { new PedidoItemEntity(1, 2, 75.00m) });
            var p2 = new PedidoEntity(2, 300.00m, new List<PedidoItemEntity> { new PedidoItemEntity(2, 1, 300.00m) });
            return new List<PedidoEntity> { p1, p2 };
        }

        public static List<ProdutoReadEntity> GerarLista_ProdutoReadEntity()
        {
            return new List<ProdutoReadEntity>
            {
                new ProdutoReadEntity(1, "Produto 1", 150.00m, true),
                new ProdutoReadEntity(2, "Produto 2", 150.00m, true)
            };
        }

        public static CriarPedidoRequest ObterCriarPedidoRequestValido()
        {
            return new CriarPedidoRequest
            {
                UsuarioId = 3,
                Itens = new List<CriarPedidoItemDto>
                {
                    new CriarPedidoItemDto { ProdutoId = 1, Quantidade = 2 },
                    new CriarPedidoItemDto { ProdutoId = 2, Quantidade = 1 }
                }
            };
        }

        public static CriarPedidoRequest ObterCriarPedidoRequestInvalido()
        {
            return new CriarPedidoRequest
            {
                UsuarioId = 0,
                Itens = new List<CriarPedidoItemDto>()
            };
        }
    }
}
