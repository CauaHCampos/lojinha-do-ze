using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using LojinhaDoZe.Shared.Events;
using pedido.api.Application.UseCases.Pedido;
using pedido.api.Domain.Resources;
using pedido.api.tests.Configurations;
using Xunit;

namespace pedido.api.tests.UseCases
{
    [Collection(nameof(InMemoryCollection))]
    public class PedidoUseCaseTests(InMemoryBaseFixture fixture)
    {
        private readonly ICriarPedidoUseCase _criarUseCase = fixture.GetService<ICriarPedidoUseCase>();
        private readonly IAtualizarStatusPedidoUseCase _atualizarUseCase = fixture.GetService<IAtualizarStatusPedidoUseCase>();

        [Trait("TestesIntegrados", "PedidoUseCaseTests")]
        [Fact(DisplayName = "CriarPedido: Sucesso")]
        public async Task CriarPedido_Sucesso()
        {
            // Arrange
            var request = DadosFixture.ObterCriarPedidoRequestValido();
            fixture.PublishEndpointMock.ClearReceivedCalls();
            fixture.GetService<pedido.api.Domain.Interfaces.IUserContext>().ObterUsuarioId().Returns(3);

            // Act
            var result = await _criarUseCase.ExecutarAsync(request);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal("Pendente", result.Data.Status);
            Assert.Equal(450.00m, result.Data.ValorTotal);

            var pedidoNoBanco = await fixture.DbContext.Pedidos
                .Include(p => p.Itens)
                .FirstOrDefaultAsync(p => p.Id == result.Data.Id);

            Assert.NotNull(pedidoNoBanco);
            Assert.Equal(pedido.api.Domain.Entities.PedidoStatus.Pendente, pedidoNoBanco.Status);
            Assert.Equal(2, pedidoNoBanco.Itens.Count);

            await fixture.PublishEndpointMock.Received(1).Publish(Arg.Is<PedidoCriadoEvent>(e => 
                e.PedidoId == result.Data.Id && e.UsuarioId == request.UsuarioId && e.ValorTotal == 450.00m));
        }

        [Trait("TestesIntegrados", "PedidoUseCaseTests")]
        [Fact(DisplayName = "CriarPedido: Erro Validação")]
        public async Task CriarPedido_ErroValidacao()
        {
            // Arrange
            var request = DadosFixture.ObterCriarPedidoRequestInvalido();
            fixture.GetService<pedido.api.Domain.Interfaces.IUserContext>().ObterUsuarioId().Returns(1); // Ensure valid user ID mock

            // Act
            var result = await _criarUseCase.ExecutarAsync(request);

            // Assert
            Assert.False(result.Success);
            Assert.Null(result.Data);
            Assert.Equal(string.Format(Mensagens.CampoObrigatorioFeminino, "lista de itens"), result.Message);
        }

        [Trait("TestesIntegrados", "PedidoUseCaseTests")]
        [Fact(DisplayName = "CriarPedido: Erro Usuário Não Autenticado")]
        public async Task CriarPedido_ErroUsuarioNaoAutenticado()
        {
            // Arrange
            var request = DadosFixture.ObterCriarPedidoRequestValido();
            fixture.GetService<pedido.api.Domain.Interfaces.IUserContext>().ObterUsuarioId()
                .Returns(x => throw new System.UnauthorizedAccessException("Usuário não autenticado ou ID inválido."));

            // Act & Assert
            await Assert.ThrowsAsync<System.UnauthorizedAccessException>(() => _criarUseCase.ExecutarAsync(request));
        }

        [Trait("TestesIntegrados", "PedidoUseCaseTests")]
        [Fact(DisplayName = "AtualizarStatusPedido: Sucesso")]
        public async Task AtualizarStatusPedido_Sucesso()
        {
            // Act
            var result = await _atualizarUseCase.ExecutarAsync(1, "Pago");

            // Assert
            Assert.True(result.Success);

            var pedidoNoBanco = await fixture.DbContext.Pedidos.FindAsync(1);
            Assert.NotNull(pedidoNoBanco);
            Assert.Equal(pedido.api.Domain.Entities.PedidoStatus.Pago, pedidoNoBanco.Status);
        }
    }
}
