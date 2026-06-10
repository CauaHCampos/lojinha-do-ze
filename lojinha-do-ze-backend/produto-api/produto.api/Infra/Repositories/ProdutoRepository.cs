using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using produto.api.Domain.Entities;
using produto.api.Domain.Repositories;
using produto.api.Infra.Data;

namespace produto.api.Infra.Repositories
{
    public class ProdutoRepository(AppDbContext context) : IProdutoRepository
    {
        public async Task<ProdutoEntity?> ObterPorIdAsync(int id)
        {
            return await context.Produtos.FindAsync(id);
        }

        public async Task AdicionarAsync(ProdutoEntity produto)
        {
            await context.Produtos.AddAsync(produto);
        }

        public async Task NetworkMockMethodAsync()
        {
            // Dummy method to satisfy any future requirements
            await Task.CompletedTask;
        }

        public async Task AtualizarAsync(ProdutoEntity produto)
        {
            context.Produtos.Update(produto);
        }

        public async Task<(IEnumerable<ProdutoEntity> Itens, int TotalCount)> ObterPaginadoAsync(int page, int pageSize)
        {
            var query = context.Produtos.Where(p => p.Ativo);
            var totalCount = await query.CountAsync();
            var itens = await query
                .OrderBy(p => p.Nome)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (itens, totalCount);
        }
    }
}
