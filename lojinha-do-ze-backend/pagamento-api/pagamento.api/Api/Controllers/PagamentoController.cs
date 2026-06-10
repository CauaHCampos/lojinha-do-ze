using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using pagamento.api.Application.DTOs.Pagamento;
using pagamento.api.Application.UseCases.Pagamento;

namespace pagamento.api.Api.Controllers
{
    [ApiController]
    [Route("api/pagamentos")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class PagamentoController(IProcessarPagamentoUseCase processarPagamentoUseCase) : BaseController
    {
        [HttpPost]
        [ProducesResponseType(typeof(PagamentoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Processar([FromBody] ProcessarPagamentoRequest request)
            => Response(await processarPagamentoUseCase.ExecutarAsync(request.PedidoId));
    }
}
