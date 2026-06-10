using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using MassTransit;
using LojinhaDoZe.Shared.Events;
using Microsoft.EntityFrameworkCore;
using pedido.api.Application.DTOs.Common;
using pedido.api.Application.DTOs.Pedido;
using pedido.api.Domain.Entities;
using pedido.api.Domain.Repositories;
using pedido.api.Domain.Resources;
using pedido.api.Infra.Data;

namespace pedido.api.Application.UseCases.Pedido
{
    public class CriarPedidoUseCase(
        IPedidoRepository pedidoRepository,
        IValidator<CriarPedidoRequest> validator,
        IPublishEndpoint publishEndpoint,
        pedido.api.Domain.Interfaces.IUserContext userContext,
        AppDbContext context,
        IUnitOfWork unitOfWork) : ICriarPedidoUseCase
    {
        public async Task<Result<PedidoResponse>> ExecutarAsync(CriarPedidoRequest request)
        {
            request.UsuarioId = userContext.ObterUsuarioId();

            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return Result<PedidoResponse>.Error(validationResult.Errors.First().ErrorMessage);
            }

            var produtoIds = request.Itens.Select(i => i.ProdutoId).Distinct().ToList();
            var produtos = await context.Produtos
                .Where(p => produtoIds.Contains(p.Id))
                .ToListAsync();

            if (produtos.Count != produtoIds.Count)
            {
                return Result<PedidoResponse>.Error(string.Format(Mensagens.CampoInvalido, "ID do produto"));
            }

            if (produtos.Any(p => !p.Ativo))
            {
                return Result<PedidoResponse>.Error("Um ou mais produtos selecionados estão inativos.");
            }

            var itensEntity = new List<PedidoItemEntity>();
            decimal valorTotal = 0;

            foreach (var item in request.Itens)
            {
                var produto = produtos.First(p => p.Id == item.ProdutoId);
                var itemEntity = new PedidoItemEntity(item.ProdutoId, item.Quantidade, produto.Preco);
                itensEntity.Add(itemEntity);
                valorTotal += item.Quantidade * produto.Preco;
            }

            var pedido = new PedidoEntity(request.UsuarioId, valorTotal, itensEntity);
            await pedidoRepository.AdicionarAsync(pedido);
            await unitOfWork.CommitAsync();

            var eventItens = pedido.Itens
                .Select(item => new PedidoItemDto(item.ProdutoId, item.Quantidade, item.PrecoUnitario))
                .ToList();

            var pedidoCriadoEvent = new PedidoCriadoEvent(pedido.Id, pedido.UsuarioId, pedido.ValorTotal, eventItens);
            await publishEndpoint.Publish(pedidoCriadoEvent);

            var responseItens = pedido.Itens
                .Select(item => new PedidoItemResponse(item.Id, item.ProdutoId, item.Quantidade, item.PrecoUnitario))
                .ToList();

            var response = new PedidoResponse(pedido.Id, pedido.UsuarioId, pedido.ValorTotal, pedido.Status.ToString(), pedido.CriadoEm, responseItens);
            return Result<PedidoResponse>.Ok(response);
        }
    }
}
