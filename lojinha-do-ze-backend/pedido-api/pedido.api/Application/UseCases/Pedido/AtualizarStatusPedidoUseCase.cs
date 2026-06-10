using pedido.api.Application.DTOs.Common;
using pedido.api.Domain.Repositories;
using pedido.api.Domain.Resources;

namespace pedido.api.Application.UseCases.Pedido
{
    public class AtualizarStatusPedidoUseCase(
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork) : IAtualizarStatusPedidoUseCase
    {
        public async Task<Result> ExecutarAsync(int pedidoId, string status)
        {
            var pedido = await pedidoRepository.ObterPorIdAsync(pedidoId);
            if (pedido == null)
            {
                return Result.Error(Mensagens.PedidoNaoEncontrado);
            }

            pedido.AtualizarStatus(status);
            await pedidoRepository.AtualizarAsync(pedido);
            await unitOfWork.CommitAsync();

            return Result.Ok();
        }
    }
}
