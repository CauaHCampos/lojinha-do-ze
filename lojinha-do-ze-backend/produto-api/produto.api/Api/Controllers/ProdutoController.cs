using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using produto.api.Application.DTOs.Produto;
using produto.api.Application.UseCases.Produto;

namespace produto.api.Api.Controllers
{
    [ApiController]
    [Route("api/produtos")]
    public class ProdutoController(
        ICriarProdutoUseCase criarProdutoUseCase,
        IObterProdutosHomeUseCase obterProdutosHomeUseCase) : BaseController
    {
        [HttpPost]
        [Microsoft.AspNetCore.Authorization.Authorize]
        [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Criar([FromBody] CriarProdutoRequest request)
            => Response(await criarProdutoUseCase.ExecutarAsync(request));

        [HttpGet]
        [ProducesResponseType(typeof(PagedProdutosResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ObterPaginado([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
            => Response(await obterProdutosHomeUseCase.ExecutarAsync(page, pageSize));
    }
}
