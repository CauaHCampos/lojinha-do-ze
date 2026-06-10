using LojinhaDoZe.Shared.Events;
using MassTransit;
using produto.api.Application.UseCases.Produto;

namespace produto.api.Application.Events
{
    public class PagamentoRealizadoEventConsumer(
        IBaixarEstoqueUseCase baixarEstoqueUseCase,
        ILogger<PagamentoRealizadoEventConsumer> logger) : IConsumer<PagamentoRealizadoEvent>
    {
        public async Task Consume(ConsumeContext<PagamentoRealizadoEvent> context)
        {
            var eventMessage = context.Message;
            logger.LogInformation("Consumindo PagamentoRealizadoEvent para o Pedido ID: {PedidoId}", eventMessage.PedidoId);

            var itens = eventMessage.Itens
                .Select(item => (item.ProdutoId, item.Quantidade))
                .ToList();

            var result = await baixarEstoqueUseCase.ExecutarAsync(itens);

            if (result.Success)
            {
                logger.LogInformation("Estoque baixado com sucesso para o Pedido ID: {PedidoId}", eventMessage.PedidoId);
            }
            else
            {
                logger.LogError("Falha ao baixar estoque para o Pedido ID: {PedidoId}. Motivo: {Motivo}", eventMessage.PedidoId, result.Message);
            }
        }
    }
}
