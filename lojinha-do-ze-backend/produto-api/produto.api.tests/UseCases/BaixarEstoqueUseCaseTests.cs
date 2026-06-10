using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using produto.api.Application.UseCases.Produto;
using produto.api.Domain.Resources;
using produto.api.tests.Configurations;
using Xunit;

namespace produto.api.tests.UseCases
{
    [Collection(nameof(InMemoryCollection))]
    public class BaixarEstoqueUseCaseTests(InMemoryBaseFixture fixture)
    {
        private readonly IBaixarEstoqueUseCase _useCase = fixture.GetService<IBaixarEstoqueUseCase>();

        [Trait("TestesIntegrados", "BaixarEstoqueUseCaseTests")]
        [Fact(DisplayName = "BaixarEstoque: Sucesso")]
        public async Task BaixarEstoque_Sucesso()
        {
            // Arrange
            // Produto ID 1 (Teclado Mecânico) tem estoque 10. Produto ID 2 (Mouse Gamer) tem estoque 5.
            var itens = new List<(int ProdutoId, int Quantidade)>
            {
                (1, 2),
                (2, 1)
            };

            // Act
            var result = await _useCase.ExecutarAsync(itens);

            // Assert
            Assert.True(result.Success);

            var teclado = await fixture.DbContext.Produtos.FindAsync(1);
            var mouse = await fixture.DbContext.Produtos.FindAsync(2);

            Assert.NotNull(teclado);
            Assert.NotNull(mouse);
            Assert.Equal(8, teclado.QuantidadeEstoque); // 10 - 2 = 8
            Assert.Equal(4, mouse.QuantidadeEstoque);   // 5 - 1 = 4
        }

        [Trait("TestesIntegrados", "BaixarEstoqueUseCaseTests")]
        [Fact(DisplayName = "BaixarEstoque: Erro Produto Não Encontrado")]
        public async Task BaixarEstoque_ErroProdutoNaoEncontrado()
        {
            // Arrange
            var itens = new List<(int ProdutoId, int Quantidade)> { (999, 1) };

            // Act
            var result = await _useCase.ExecutarAsync(itens);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(Mensagens.ProdutoNaoEncontrado, result.Message);
        }

        [Trait("TestesIntegrados", "BaixarEstoqueUseCaseTests")]
        [Fact(DisplayName = "BaixarEstoque: Erro Estoque Insuficiente")]
        public async Task BaixarEstoque_ErroEstoqueInsuficiente()
        {
            // Arrange
            // Produto ID 3 (Fone de Ouvido) tem estoque 0.
            var itens = new List<(int ProdutoId, int Quantidade)> { (3, 1) };

            // Act
            var result = await _useCase.ExecutarAsync(itens);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(string.Format(Mensagens.EstoqueInsuficiente, "Fone de Ouvido"), result.Message);
        }
    }
}
