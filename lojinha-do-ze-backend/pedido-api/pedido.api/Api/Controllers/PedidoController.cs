using Microsoft.AspNetCore.Mvc;
using pedido.api.Application.DTOs.Pedido;
using pedido.api.Application.UseCases.Pedido;

namespace pedido.api.Api.Controllers
{
    [ApiController]
    [Route("api/pedidos")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class PedidoController(ICriarPedidoUseCase criarPedidoUseCase) : BaseController
    {
        [HttpPost]
        [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Criar([FromBody] CriarPedidoRequest request)
            => Response(await criarPedidoUseCase.ExecutarAsync(request));
    }
}
