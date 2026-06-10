using Microsoft.AspNetCore.Mvc;
using pedido.api.Application.DTOs.Common;

namespace pedido.api.Api.Controllers
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected new IActionResult Response<T>(Result<T> result)
        {
            if (!result.Success)
            {
                return BadRequest(new { mensagem = result.Message });
            }

            return Ok(result.Data);
        }

        protected new IActionResult Response(Result result)
        {
            if (!result.Success)
            {
                return BadRequest(new { mensagem = result.Message });
            }

            return Ok();
        }
    }
}
