using System.Threading.Tasks;
using pagamento.api.Application.DTOs.Common;
using pagamento.api.Application.DTOs.Pagamento;

namespace pagamento.api.Application.UseCases.Pagamento
{
    public interface IProcessarPagamentoUseCase
    {
        Task<Result<PagamentoResponse>> ExecutarAsync(int pedidoId);
    }
}
