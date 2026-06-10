using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MassTransit;
using LojinhaDoZe.Shared.Events;
using Microsoft.EntityFrameworkCore;
using pagamento.api.Application.DTOs.Common;
using pagamento.api.Application.DTOs.Pagamento;
using pagamento.api.Domain.Entities;
using pagamento.api.Domain.Repositories;
using pagamento.api.Domain.Resources;
using pagamento.api.Infra.Data;
using Microsoft.Extensions.Logging;

namespace pagamento.api.Application.UseCases.Pagamento
{
    public class ProcessarPagamentoUseCase(
        IPagamentoRepository pagamentoRepository,
        IPublishEndpoint publishEndpoint,
        ILogger<ProcessarPagamentoUseCase> logger,
        AppDbContext context,
        IUnitOfWork unitOfWork) : IProcessarPagamentoUseCase
    {
        public async Task<Result<PagamentoResponse>> ExecutarAsync(int pedidoId)
        {
            logger.LogInformation("Iniciando processamento do pagamento para o Pedido ID: {PedidoId}", pedidoId);

            var pedido = await context.Pedidos
                .Include(p => p.Itens)
                .FirstOrDefaultAsync(p => p.Id == pedidoId);

            if (pedido == null)
            {
                logger.LogWarning("Pedido ID: {PedidoId} não encontrado.", pedidoId);
                return Result<PagamentoResponse>.Error(Mensagens.PedidoNaoEncontrado);
            }

            var valor = pedido.ValorTotal;

            if (valor <= 0)
            {
                logger.LogWarning("Pagamento recusado para o Pedido ID: {PedidoId}. Motivo: valor inválido {Valor}", pedidoId, valor);

                var pagamentoRecusado = new PagamentoEntity(pedidoId, valor, "RECUSADO");
                await pagamentoRepository.AdicionarAsync(pagamentoRecusado);
                await unitOfWork.CommitAsync();

                await publishEndpoint.Publish(new PagamentoRecusadoEvent(pedidoId, Mensagens.PagamentoRecusadoValorInvalido));

                return Result<PagamentoResponse>.Error(Mensagens.PagamentoRecusadoValorInvalido);
            }

            var pagamentoAprovado = new PagamentoEntity(pedidoId, valor, "APROVADO");
            await pagamentoRepository.AdicionarAsync(pagamentoAprovado);
            await unitOfWork.CommitAsync();

            logger.LogInformation("Pagamento aprovado para o Pedido ID: {PedidoId}", pedidoId);

            var eventItens = pedido.Itens
                .Select(item => new PedidoItemDto(item.ProdutoId, item.Quantidade, item.PrecoUnitario))
                .ToList();

            await publishEndpoint.Publish(new PagamentoRealizadoEvent(pedidoId, valor, eventItens));

            var response = new PagamentoResponse(pagamentoAprovado.Id, pagamentoAprovado.PedidoId, pagamentoAprovado.Valor, pagamentoAprovado.StatusPagamento, pagamentoAprovado.CriadoEm);
            return Result<PagamentoResponse>.Ok(response);
        }
    }
}
