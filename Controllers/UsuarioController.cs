using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GerenciamentoDeTarefasApi.Data;
using GerenciamentoDeTarefasApi.Models;
using GerenciamentoDeTarefasApi.Services.UsuarioService;
using GerenciamentoDeTarefasApi.DTOs;

namespace GerenciamentoDeTarefasApi.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class UsuarioController : ControllerBase
  {
    private readonly IUsuarioInterface _usuarioInterface;

    public UsuarioController(IUsuarioInterface usuarioInterface)
    {
      _usuarioInterface = usuarioInterface;
    }

    [HttpPost("login")]
    public async Task<ActionResult<ServiceResponse<string>>> Login([FromBody] Login login)
    {
      ServiceResponse<string> serviceResponse = await _usuarioInterface.Login(login);

      if (!serviceResponse.Sucesso)
        return BadRequest(serviceResponse);

      return Ok(serviceResponse);
    }

    [HttpGet("obter")]
    public async Task<ActionResult<ServiceResponse<List<UsuarioResponse>>>> ObterUsuarios()
    {
      return Ok(await _usuarioInterface.ObterUsuarios());
    }

    [HttpGet("obter/{id}")]
    public async Task<ActionResult<ServiceResponse<UsuarioResponse>>> ObterUsuarioPorId(int id)
    {
      ServiceResponse<UsuarioResponse> serviceResponse = await _usuarioInterface.ObterUsuarioPorId(id);

      return Ok(serviceResponse);
    }

    [HttpPut("editar")]
    public async Task<ActionResult<ServiceResponse<List<UsuarioResponse>>>> EditarUsuario(Usuario usuario)
    {
      ServiceResponse<List<UsuarioResponse>> serviceResponse = await _usuarioInterface.EditarUsuario(usuario);

      return Ok(serviceResponse);
    }

    [HttpPost("criar")]
    public async Task<ActionResult<ServiceResponse<List<UsuarioResponse>>>> CriarUsuario(Usuario usuario)
    {
      ServiceResponse<List<UsuarioResponse>> serviceResponse = await _usuarioInterface.CriarUsuario(usuario);

      return Ok(serviceResponse);
    
    }

    [HttpDelete("deletar/{id}")]
    public async Task<ActionResult<ServiceResponse<List<UsuarioResponse>>>> DeletarUsuario(int id)
    {
      ServiceResponse<List<UsuarioResponse>> serviceResponse = await _usuarioInterface.DeletarUsuario(id);

      return Ok(serviceResponse);
    }
  }
}
