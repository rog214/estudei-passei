using System;
using System.Security.Claims;
using EstudeiPassei.Api.Domain;
using Microsoft.AspNetCore.Mvc;

namespace EstudeiPassei.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected Guid? ObterUsuarioId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out var id) ? id : null;
    }

    protected string ObterEmailUsuario()
    {
        return User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
    }

    protected ActionResult ResponderFalha(Resultado resultado)
    {
        return StatusCode(resultado.CodigoStatus, new { mensagem = resultado.MensagemErro });
    }
}
