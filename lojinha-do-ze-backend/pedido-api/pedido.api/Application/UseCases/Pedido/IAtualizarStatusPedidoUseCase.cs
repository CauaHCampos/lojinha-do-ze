using System.Threading.Tasks;
using pedido.api.Application.DTOs.Common;

namespace pedido.api.Application.UseCases.Pedido
{
    public interface IAtualizarStatusPedidoUseCase
    {
        Task<Result> ExecutarAsync(int pedidoId, string status);
    }
}
