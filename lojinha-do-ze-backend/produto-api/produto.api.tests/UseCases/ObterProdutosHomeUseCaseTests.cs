using System.Linq;
using System.Threading.Tasks;
using Xunit;
using produto.api.Application.UseCases.Produto;
using produto.api.tests.Configurations;

namespace produto.api.tests.UseCases
{
    [Collection(nameof(InMemoryCollection))]
    public class ObterProdutosHomeUseCaseTests(InMemoryBaseFixture fixture)
    {
        private readonly IObterProdutosHomeUseCase _useCase = fixture.GetService<IObterProdutosHomeUseCase>();

        [Trait("TestesIntegrados", "ObterProdutosHomeUseCaseTests")]
        [Fact(DisplayName = "ObterProdutosHome: Sucesso")]
        public async Task ObterProdutosHome_Sucesso()
        {
            // Arrange
            int page = 1;
            int pageSize = 2;

            // Act
            var result = await _useCase.ExecutarAsync(page, pageSize);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal(page, result.Data.Page);
            Assert.Equal(pageSize, result.Data.PageSize);
            Assert.Equal(3, result.Data.TotalCount); // 3 active products total (1 inactive is ignored)
            Assert.Equal(2, result.Data.Itens.Count()); // returns max pageSize items

            var primeiroProduto = result.Data.Itens.First();
            Assert.NotNull(primeiroProduto.ImagemUrl);
            Assert.StartsWith("http", primeiroProduto.ImagemUrl);
        }

        [Trait("TestesIntegrados", "ObterProdutosHomeUseCaseTests")]
        [Fact(DisplayName = "ObterProdutosHome: Apenas Ativos")]
        public async Task ObterProdutosHome_ApenasAtivos()
        {
            // Arrange
            int page = 1;
            int pageSize = 10;

            // Act
            var result = await _useCase.ExecutarAsync(page, pageSize);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.DoesNotContain(result.Data.Itens, p => p.Nome == "Produto Inativo" || !p.Ativo);
        }

        [Trait("TestesIntegrados", "ObterProdutosHomeUseCaseTests")]
        [Fact(DisplayName = "ObterProdutosHome: Erro Pagina Invalida")]
        public async Task ObterProdutosHome_ErroPaginaInvalida()
        {
            // Arrange
            int page = 0;
            int pageSize = 10;

            // Act
            var result = await _useCase.ExecutarAsync(page, pageSize);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("A página deve ser maior que zero.", result.Message);
        }

        [Trait("TestesIntegrados", "ObterProdutosHomeUseCaseTests")]
        [Fact(DisplayName = "ObterProdutosHome: Erro Tamanho Pagina Invalido")]
        public async Task ObterProdutosHome_ErroTamanhoPaginaInvalido()
        {
            // Arrange
            int page = 1;
            int pageSize = 0;

            // Act
            var result = await _useCase.ExecutarAsync(page, pageSize);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("O tamanho da página deve ser maior que zero.", result.Message);
        }
    }
}
