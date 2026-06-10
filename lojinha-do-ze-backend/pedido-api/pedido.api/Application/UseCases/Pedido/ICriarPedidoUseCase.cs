using System.Threading.Tasks;
using pedido.api.Application.DTOs.Common;
using pedido.api.Application.DTOs.Pedido;

namespace pedido.api.Application.UseCases.Pedido
{
    public interface ICriarPedidoUseCase
    {
        Task<Result<PedidoResponse>> ExecutarAsync(CriarPedidoRequest request);
    }
}
