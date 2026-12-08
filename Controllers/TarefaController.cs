using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GerenciamentoDeTarefasApi.Data;
using GerenciamentoDeTarefasApi.Models;
using GerenciamentoDeTarefasApi.Services.TarefaService;

namespace GerenciamentoDeTarefasApi.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class TarefaController : ControllerBase
  {
    private readonly ITarefaInterface _tarefaService;

    public TarefaController(ITarefaInterface tarefaService)
    {
      _tarefaService = tarefaService;
    }

    [HttpGet("obter")]
    public async Task<ActionResult<ServiceResponse<List<Tarefa>>>> ObterTarefas()
    {
      return Ok(await _tarefaService.ObterTarefas());
    }

    [HttpGet("obter/{id}")]
    public async Task<ActionResult<ServiceResponse<Tarefa>>> ObterTarefaPorId(int id)
    {
      ServiceResponse<Tarefa> serviceResponse = await _tarefaService.ObterTarefaPorId(id);

      return Ok(serviceResponse);
    }

    [HttpPut("editar")]
    public async Task<ActionResult<ServiceResponse<List<Tarefa>>>> EditarTarefa(Tarefa tarefa)
    {
      ServiceResponse<List<Tarefa>> serviceResponse = await _tarefaService.EditarTarefa(tarefa);

      return Ok(serviceResponse);
    }

    [HttpPost("criar")]
    public async Task<ActionResult<ServiceResponse<List<Tarefa>>>> CriarTarefa(Tarefa tarefa)
    {
      ServiceResponse<List<Tarefa>> serviceResponse = await _tarefaService.CriarTarefa(tarefa);

      return Ok(serviceResponse);
    }

    [HttpDelete("deletar/{id}")]
    public async Task<ActionResult<ServiceResponse<List<Tarefa>>>> DeletarTarefa(int id)
    {
      ServiceResponse<List<Tarefa>> serviceResponse = await _tarefaService.DeletarTarefa(id);

      return Ok(serviceResponse);
    }
  }
}
