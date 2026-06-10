using System.Threading.Tasks;
using pagamento.api.Domain.Entities;
using pagamento.api.Domain.Repositories;
using pagamento.api.Infra.Data;

namespace pagamento.api.Infra.Repositories
{
    public class PagamentoRepository(AppDbContext context) : IPagamentoRepository
    {
        public async Task AdicionarAsync(PagamentoEntity pagamento)
        {
            await context.Pagamentos.AddAsync(pagamento);
        }
    }
}
