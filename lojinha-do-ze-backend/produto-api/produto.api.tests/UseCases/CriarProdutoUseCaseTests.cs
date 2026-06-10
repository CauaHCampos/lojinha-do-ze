using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using produto.api.Application.UseCases.Produto;
using produto.api.Domain.Resources;
using produto.api.tests.Configurations;
using Xunit;

namespace produto.api.tests.UseCases
{
    [Collection(nameof(InMemoryCollection))]
    public class CriarProdutoUseCaseTests(InMemoryBaseFixture fixture)
    {
        private readonly ICriarProdutoUseCase _useCase = fixture.GetService<ICriarProdutoUseCase>();

        [Trait("TestesIntegrados", "CriarProdutoUseCaseTests")]
        [Fact(DisplayName = "CriarProduto: Sucesso")]
        public async Task CriarProduto_Sucesso()
        {
            // Arrange
            var request = DadosFixture.ObterCriarProdutoRequestValido();

            // Act
            var result = await _useCase.ExecutarAsync(request);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal(request.Nome, result.Data.Nome);
            Assert.Equal(request.Preco, result.Data.Preco);

            var produtoNoBanco = await fixture.DbContext.Produtos.FirstOrDefaultAsync(p => p.Id == result.Data.Id);
            Assert.NotNull(produtoNoBanco);
            Assert.Equal(request.Nome, produtoNoBanco.Nome);
        }

        [Trait("TestesIntegrados", "CriarProdutoUseCaseTests")]
        [Fact(DisplayName = "CriarProduto: Erro Preço Inválido")]
        public async Task CriarProduto_ErroPrecoInvalido()
        {
            // Arrange
            var request = DadosFixture.ObterCriarProdutoRequestPrecoInvalido();

            // Act
            var result = await _useCase.ExecutarAsync(request);

            // Assert
            Assert.False(result.Success);
            Assert.Null(result.Data);
            Assert.Equal(string.Format(Mensagens.CampoValorMinimo, "preço", 0), result.Message);
        }
    }
}
