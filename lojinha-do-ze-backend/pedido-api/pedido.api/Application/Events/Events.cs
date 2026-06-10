using System.Collections.Generic;

namespace LojinhaDoZe.Shared.Events
{
    public record PedidoCriadoEvent(int PedidoId, int UsuarioId, decimal ValorTotal, List<PedidoItemDto> Itens);
    public record PedidoItemDto(int ProdutoId, int Quantidade, decimal PrecoUnitario);
    
    public record PagamentoRealizadoEvent(int PedidoId, decimal Valor, List<PedidoItemDto> Itens);
    public record PagamentoRecusadoEvent(int PedidoId, string Motivo);
}
