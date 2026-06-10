using System.Threading.Tasks;
using MassTransit;
using LojinhaDoZe.Shared.Events;
using pedido.api.Application.UseCases.Pedido;
using Microsoft.Extensions.Logging;

namespace pedido.api.Application.Events
{
    public class PagamentoRecusadoEventConsumer(
        IAtualizarStatusPedidoUseCase atualizarStatusPedidoUseCase,
        ILogger<PagamentoRecusadoEventConsumer> logger) : IConsumer<PagamentoRecusadoEvent>
    {
        public async Task Consume(ConsumeContext<PagamentoRecusadoEvent> context)
        {
            var message = context.Message;
            logger.LogInformation("Consumindo PagamentoRecusadoEvent para o Pedido ID: {PedidoId}", message.PedidoId);

            var result = await atualizarStatusPedidoUseCase.ExecutarAsync(message.PedidoId, "Cancelado");

            if (result.Success)
            {
                logger.LogInformation("Pedido ID: {PedidoId} atualizado para Cancelado", message.PedidoId);
            }
            else
            {
                logger.LogError("Falha ao atualizar status do Pedido ID: {PedidoId} para Cancelado. Motivo: {Motivo}", message.PedidoId, result.Message);
            }
        }
    }
}
