using Microsoft.AspNetCore.Mvc;
namespace ApplyLog.API.Controllers;
using ApplyLog.API.DTOs;
using ApplyLog.API.Servicos;

[ApiController]
[Route("api/empresas")]
public class EmpresasController: ControllerBase
{
    private readonly IEmpresaServico _servico;

    public EmpresasController(IEmpresaServico servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task <IActionResult> Listar()
    {
        var empresas = await _servico.Listar();
        return Ok(empresas);
    }

    [HttpGet("{id:int}")]

    public async Task <IActionResult> BuscarPorId(int id)
    {
        var empresa = await _servico.BuscarPorId(id);
        if(empresa == null)
        {
            return NotFound("Empresa não encontrada.");
        }

        return Ok(empresa);
    }

    [HttpPost]
    public async Task <IActionResult> Criar(CriarEmpresaDto dados)
    {
        var empresa = await _servico.Criar(dados);
        return StatusCode(201, empresa);
    }

    [HttpPut("{id:int}")]

    public async Task <IActionResult> Atualizar(int id, AtualizarEmpresaDto dados)
    {
        var empresa = await _servico.Atualizar(id, dados);
        if(empresa == null)
        {
            return NotFound("Empresa não encontrada.");
        }

        return Ok(empresa);

    }

    [HttpDelete("{id:int}")]

    public async Task <IActionResult> Excluir(int id)
    {
        var resultado = await _servico.Excluir(id);
        if (resultado == ResultadoExclusaoEmpresa.NaoEncontrada)
        {
            return NotFound("Empresa não encontrada.");
        }

        if(resultado == ResultadoExclusaoEmpresa.PossuiCandidaturas)
        {
            return Conflict("Não é possível excluir uma empresa que possui candidaturas vinculadas.");
        }

        return NoContent();
    }

}