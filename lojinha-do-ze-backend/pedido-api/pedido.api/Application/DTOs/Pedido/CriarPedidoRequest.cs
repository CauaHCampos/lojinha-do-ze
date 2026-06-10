using System.Collections.Generic;

namespace pedido.api.Application.DTOs.Pedido
{
    public class CriarPedidoRequest
    {
        public int UsuarioId { get; set; }
        public List<CriarPedidoItemDto> Itens { get; set; } = new();
    }

    public class CriarPedidoItemDto
    {
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }
}
