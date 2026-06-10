using System.Threading.Tasks;
using pagamento.api.Domain.Entities;

namespace pagamento.api.Domain.Repositories
{
    public interface IPagamentoRepository
    {
        Task AdicionarAsync(PagamentoEntity pagamento);
    }
}
