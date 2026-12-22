using Microsoft.AspNetCore.Mvc;
namespace ApplyLog.API.Controllers;
using ApplyLog.API.Dados;
using Microsoft.EntityFrameworkCore;
using ApplyLog.API.DTOs;
using ApplyLog.API.Modelos;

[ApiController]
[Route("api/empresas")]
public class EmpresasController: ControllerBase
{
    private readonly ApplyLogContexto _contexto;

    public EmpresasController(ApplyLogContexto contexto)
    {
        _contexto = contexto;
    }

    [HttpGet]
    public async Task <IActionResult> Listar()
    {
        var empresas = await _contexto.Empresas.ToListAsync();
        return Ok(empresas);
    }

    [HttpGet("{id:int}")]

    public async Task <IActionResult> BuscarPorId(int id)
    {
        var empresa = await _contexto.Empresas.FindAsync(id);
        if(empresa == null)
        {
            return NotFound("Empresa não encontrada.");
        }

        return Ok(empresa);
    }

    [HttpPost]
    public async Task <IActionResult> Criar(CriarEmpresaDto dados)
    {
        var empresa = new Empresa();

        PreencherEmpresa(empresa, dados);

        _contexto.Empresas.Add(empresa);
        await _contexto.SaveChangesAsync();
        return StatusCode(201, empresa);
    }

    [HttpPut("{id:int}")]

    public async Task <IActionResult> Atualizar(int id, AtualizarEmpresaDto dados)
    {
        var empresa = await _contexto.Empresas.FindAsync(id);
        if(empresa == null)
        {
            return NotFound("Empresa não encontrada.");
        }

        PreencherEmpresa(empresa, dados);

        await _contexto.SaveChangesAsync();
        return Ok(empresa);

    }

    [HttpDelete("{id:int}")]

    public async Task <IActionResult> Excluir(int id)
    {
        var empresa = await _contexto.Empresas.FindAsync(id);
        if(empresa == null)
        {
            return NotFound("Empresa não encontrada.");
        }
        
        var possuiCandidaturas = await _contexto.Candidaturas
        .AnyAsync(c => c.EmpresaId == id);

        if(possuiCandidaturas)
        {
            return Conflict("Não é possível excluir uma empresa que possui candidaturas vinculadas.");
        }

        _contexto.Empresas.Remove(empresa);
        await _contexto.SaveChangesAsync();
        return NoContent();
    }

    private void PreencherEmpresa(Empresa empresa, EmpresaBaseDto dados)
    {
        empresa.Nome = dados.Nome;
        empresa.Site = dados.Site;
    }

}