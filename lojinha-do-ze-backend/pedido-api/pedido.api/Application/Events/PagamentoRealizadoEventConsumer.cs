using System.Threading.Tasks;
using MassTransit;
using LojinhaDoZe.Shared.Events;
using pedido.api.Application.UseCases.Pedido;
using Microsoft.Extensions.Logging;

namespace pedido.api.Application.Events
{
    public class PagamentoRealizadoEventConsumer(
        IAtualizarStatusPedidoUseCase atualizarStatusPedidoUseCase,
        ILogger<PagamentoRealizadoEventConsumer> logger) : IConsumer<PagamentoRealizadoEvent>
    {
        public async Task Consume(ConsumeContext<PagamentoRealizadoEvent> context)
        {
            var message = context.Message;
            logger.LogInformation("Consumindo PagamentoRealizadoEvent para o Pedido ID: {PedidoId}", message.PedidoId);

            var result = await atualizarStatusPedidoUseCase.ExecutarAsync(message.PedidoId, "Pago");

            if (result.Success)
            {
                logger.LogInformation("Pedido ID: {PedidoId} atualizado para Pago", message.PedidoId);
            }
            else
            {
                logger.LogError("Falha ao atualizar status do Pedido ID: {PedidoId} para Pago. Motivo: {Motivo}", message.PedidoId, result.Message);
            }
        }
    }
}
