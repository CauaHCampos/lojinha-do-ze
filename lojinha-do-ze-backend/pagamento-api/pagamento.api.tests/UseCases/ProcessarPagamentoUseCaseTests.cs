using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using LojinhaDoZe.Shared.Events;
using pagamento.api.Application.UseCases.Pagamento;
using pagamento.api.Domain.Resources;
using pagamento.api.tests.Configurations;
using Xunit;

namespace pagamento.api.tests.UseCases
{
    [Collection(nameof(InMemoryCollection))]
    public class ProcessarPagamentoUseCaseTests(InMemoryBaseFixture fixture)
    {
        private readonly IProcessarPagamentoUseCase _useCase = fixture.GetService<IProcessarPagamentoUseCase>();

        [Trait("TestesIntegrados", "ProcessarPagamentoUseCaseTests")]
        [Fact(DisplayName = "ProcessarPagamento: Sucesso")]
        public async Task ProcessarPagamento_Sucesso()
        {
            // Arrange
            var request = DadosFixture.ObterProcessarPagamentoRequestValido();
            fixture.PublishEndpointMock.ClearReceivedCalls();

            // Act
            var result = await _useCase.ExecutarAsync(request.PedidoId);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal("APROVADO", result.Data.StatusPagamento);
            Assert.Equal(350.00m, result.Data.Valor);

            var pagamentoNoBanco = await fixture.DbContext.Pagamentos.FirstOrDefaultAsync(p => p.Id == result.Data.Id);
            Assert.NotNull(pagamentoNoBanco);
            Assert.Equal("APROVADO", pagamentoNoBanco.StatusPagamento);

            await fixture.PublishEndpointMock.Received(1).Publish(Arg.Is<PagamentoRealizadoEvent>(e => 
                e.PedidoId == request.PedidoId && e.Valor == 350.00m));
        }

        [Trait("TestesIntegrados", "ProcessarPagamentoUseCaseTests")]
        [Fact(DisplayName = "ProcessarPagamento: Erro Valor Inválido")]
        public async Task ProcessarPagamento_ErroValorInvalido()
        {
            // Arrange
            var request = DadosFixture.ObterProcessarPagamentoRequestInvalido();
            fixture.PublishEndpointMock.ClearReceivedCalls();

            // Act
            var result = await _useCase.ExecutarAsync(request.PedidoId);

            // Assert
            Assert.False(result.Success);
            Assert.Null(result.Data);
            Assert.Equal(Mensagens.PagamentoRecusadoValorInvalido, result.Message);

            await fixture.PublishEndpointMock.Received(1).Publish(Arg.Is<PagamentoRecusadoEvent>(e => 
                e.PedidoId == request.PedidoId && e.Motivo == Mensagens.PagamentoRecusadoValorInvalido));
        }
    }
}
