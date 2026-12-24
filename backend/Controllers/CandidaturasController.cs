namespace ApplyLog.API.Controllers;
using Microsoft.AspNetCore.Mvc;
using ApplyLog.API.DTOs;
using ApplyLog.API.Servicos;

[ApiController]
[Route("api/candidaturas")]
public class CandidaturasController : ControllerBase
{
    private readonly ICandidaturaServico _servico;

    public CandidaturasController(ICandidaturaServico servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? status
    , [FromQuery] string? modalidade
    , [FromQuery] string? cargo
    , [FromQuery] string? empresa)
    {
        var candidaturas = await _servico.Listar(status, modalidade, cargo, empresa);
        return Ok(candidaturas);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(CriarCandidaturaDto dados)
    {
        var candidatura = await _servico.Criar(dados);
        if (candidatura == null)
        {
            return BadRequest("A empresa informada não existe.");
        }

        return StatusCode(201, candidatura);

    }

    [HttpGet("{id:int}")]

    public async Task<IActionResult> BuscarPorId(int id)
    {
        var candidatura = await _servico.BuscarPorId(id);

        if (candidatura == null)
        {
            return NotFound("Candidatura não encontrada.");
        }

        return Ok(candidatura);
    }

    [HttpPut("{id:int}")]

    public async Task<IActionResult> Atualizar(int id, AtualizarCandidaturaDto dados)
    {
        var resultado = await _servico.Atualizar(id, dados);

        if (resultado.Resultado == ResultadoAtualizacaoCandidatura.NaoEncontrada)
        {
            return NotFound("Candidatura não encontrada.");
        }

        if (resultado.Resultado == ResultadoAtualizacaoCandidatura.EmpresaInexistente)
        {
            return BadRequest("Empresa não encontrada.");
        }

        return Ok(resultado.Candidatura);

    }

    [HttpDelete("{id:int}")]

    public async Task<IActionResult> Excluir(int id)
    {
       var excluida = await _servico.Excluir(id);
       if(!excluida)
        {
            return NotFound("Candidatura não encontrada.");
        }

        return NoContent();
    }

}