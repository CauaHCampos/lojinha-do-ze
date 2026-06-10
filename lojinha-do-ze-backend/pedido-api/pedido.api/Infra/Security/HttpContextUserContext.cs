using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using pedido.api.Domain.Interfaces;

namespace pedido.api.Infra.Security
{
    public class HttpContextUserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
    {
        public int ObterUsuarioId()
        {
            var user = httpContextAccessor.HttpContext?.User;
            var claim = user?.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null || !int.TryParse(claim.Value, out var usuarioId))
            {
                throw new UnauthorizedAccessException("Usuário não autenticado ou ID inválido.");
            }

            return usuarioId;
        }
    }
}
