using System;
using System.Linq;
using System.Threading.Tasks;
using MassTransit;
using LojinhaDoZe.Shared.Events;
using pagamento.api.Application.UseCases.Pagamento;
using Microsoft.Extensions.Logging;

namespace pagamento.api.Application.Events
{
    public class PedidoCriadoEventConsumer(
        IProcessarPagamentoUseCase processarPagamentoUseCase,
        ILogger<PedidoCriadoEventConsumer> logger) : IConsumer<PedidoCriadoEvent>
    {
        public async Task Consume(ConsumeContext<PedidoCriadoEvent> context)
        {
            var message = context.Message;
            logger.LogInformation("Consumindo PedidoCriadoEvent para o Pedido ID: {PedidoId}", message.PedidoId);

            var result = await processarPagamentoUseCase.ExecutarAsync(message.PedidoId);

            if (result.Success)
            {
                logger.LogInformation("Pagamento processado com sucesso para o Pedido ID: {PedidoId}", message.PedidoId);
            }
            else
            {
                logger.LogWarning("Falha ao processar pagamento para o Pedido ID: {PedidoId}. Motivo: {Motivo}", message.PedidoId, result.Message);
            }
        }
    }
}
