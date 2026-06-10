using produto.api.Application.DTOs.Common;
using produto.api.Domain.Repositories;
using produto.api.Domain.Resources;

namespace produto.api.Application.UseCases.Produto
{
    public class BaixarEstoqueUseCase(
        IProdutoRepository produtoRepository,
        IUnitOfWork unitOfWork) : IBaixarEstoqueUseCase
    {
        public async Task<Result> ExecutarAsync(List<(int ProdutoId, int Quantidade)> itens)
        {
            var produtosParaAtualizar = new List<Domain.Entities.ProdutoEntity>();

            foreach (var (ProdutoId, Quantidade) in itens)
            {
                var produto = await produtoRepository.ObterPorIdAsync(ProdutoId);
                if (produto == null)
                    return Result.Error(Mensagens.ProdutoNaoEncontrado);

                try
                {
                    produto.DebitarEstoque(Quantidade);
                    produtosParaAtualizar.Add(produto);
                }
                catch (InvalidOperationException)
                {
                    return Result.Error(string.Format(Mensagens.EstoqueInsuficiente, produto.Nome));
                }
                catch (ArgumentException ex)
                {
                    return Result.Error(ex.Message);
                }
            }

            foreach (var produto in produtosParaAtualizar)
                await produtoRepository.AtualizarAsync(produto);

            await unitOfWork.CommitAsync();

            return Result.Ok();
        }
    }
}
