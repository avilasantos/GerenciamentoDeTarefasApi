using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace GerenciamentoDeTarefasApi.Services.UsuarioService
{
  public class UsuarioLogadoService
  {
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UsuarioLogadoService(
        IHttpContextAccessor httpContextAccessor)
    {
      _httpContextAccessor = httpContextAccessor;
    }

    public int ObterUsuarioId()
    {
      var usuario = _httpContextAccessor.HttpContext?.User;

      if (usuario == null || !usuario.Identity!.IsAuthenticated)
      {
        throw new UnauthorizedAccessException(
            "A requisição não possui um usuário autenticado."
        );
      }

      var usuarioId = usuario.FindFirstValue(
          ClaimTypes.NameIdentifier
      );

      if (!int.TryParse(usuarioId, out int id))
      {
        throw new UnauthorizedAccessException(
            "O token não contém um ID de usuário válido."
        );
      }

      return id;
    }
  }
}