using Microsoft.AspNetCore.Mvc;
namespace ApplyLog.API.Controllers;
using ApplyLog.API.Dados;
using Microsoft.EntityFrameworkCore;
using ApplyLog.API.DTOs;
using ApplyLog.API.Modelos;

[ApiController]
[Route("api/candidaturas")]
public class CandidaturasController: ControllerBase
{
    private readonly ApplyLogContexto _contexto;

    public CandidaturasController(ApplyLogContexto contexto)
    {
        _contexto = contexto;
    }

    [HttpGet]
    public async Task <IActionResult> Listar([FromQuery] string? status
    , [FromQuery]string? modalidade
    , [FromQuery] string? cargo
    , [FromQuery] string? empresa)

    {
        var consulta = _contexto.Candidaturas.AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            consulta = consulta.Where(c => c.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(modalidade))
        {
            consulta = consulta.Where(c => c.Modalidade == modalidade);
        }

        if (!string.IsNullOrWhiteSpace(cargo))
        {
           consulta = consulta.Where(c => c.Cargo.Contains(cargo));
        }

        if (!string.IsNullOrWhiteSpace(empresa))
        {
            consulta = consulta.Where(c => c.Empresa!.Nome.Contains(empresa));
        }

        var candidaturas = await consulta
        .OrderByDescending(c => c.DataCandidatura)
        .Select(c => new
        {
            c.Id,
            c.EmpresaId,
            NomeEmpresa = c.Empresa!.Nome,
            c.Cargo,
            c.Modalidade,
            c.Status,
            c.Remuneracao,
            c.DataCandidatura,
            c.LinkVaga,
            c.Observacoes

        }).ToListAsync();
        
        return Ok(candidaturas);
    }

    [HttpPost]
    public async Task <IActionResult> Criar(CriarCandidaturaDto dados)
    {
        var empresaExiste = await _contexto.Empresas
        .AnyAsync(e => e.Id == dados.EmpresaId);

        if (!empresaExiste)
        {
            return BadRequest("A empresa informada não existe.");
        }
            
        var candidatura = new Candidatura();

        candidatura.EmpresaId = dados.EmpresaId;
        candidatura.Cargo = dados.Cargo;
        candidatura.Modalidade = dados.Modalidade;
        candidatura.Status = dados.Status;
        candidatura.Remuneracao = dados.Remuneracao;
        candidatura.DataCandidatura = dados.DataCandidatura!.Value;
        candidatura.LinkVaga = dados.LinkVaga;
        candidatura.Observacoes = dados.Observacoes;
        
        _contexto.Candidaturas.Add(candidatura);
        await _contexto.SaveChangesAsync();
        return StatusCode(201, candidatura);

    }

    [HttpGet("{id:int}")]

    public async Task <IActionResult> BuscarPorId(int id)
    {
        var candidatura = await _contexto.Candidaturas
        .Where(c => c.Id == id)
        .Select(c => new
        {
            c.Id,
            c.EmpresaId,
            NomeEmpresa = c.Empresa!.Nome,
            c.Cargo,
            c.Modalidade,
            c.Status,
            c.Remuneracao,
            c.DataCandidatura,
            c.LinkVaga,
            c.Observacoes
        }).FirstOrDefaultAsync();

        if(candidatura == null)
        {
            return NotFound("Candidatura não encontrada.");
        }

        return Ok(candidatura);
    }
    
    [HttpPut("{id:int}")]

    public async Task <IActionResult> Atualizar(int id, AtualizarCandidaturaDto dados)
    {
        var candidatura = await _contexto.Candidaturas.FindAsync(id);
        if(candidatura == null)
        {
            return NotFound("Candidatura não encontrada.");
        }

        var empresaExiste = await _contexto.Empresas
        .AnyAsync(e => e.Id == dados.EmpresaId);

        if (!empresaExiste)
        {
            return StatusCode(400, "Empresa não encontrada.");
        }

        candidatura.EmpresaId = dados.EmpresaId;
        candidatura.Cargo = dados.Cargo;
        candidatura.Modalidade = dados.Modalidade;
        candidatura.Status = dados.Status;
        candidatura.Remuneracao = dados.Remuneracao;
        candidatura.DataCandidatura = dados.DataCandidatura!.Value;
        candidatura.LinkVaga = dados.LinkVaga;
        candidatura.Observacoes = dados.Observacoes;

        await _contexto.SaveChangesAsync();
        return Ok(candidatura);
        
    }

    [HttpDelete("{id:int}")]

    public async Task <IActionResult> Excluir(int id)
    {
        var candidatura = await _contexto.Candidaturas.FindAsync(id);
        if(candidatura == null)
        {
            return NotFound("Candidatura não encontrada.");
        }

        _contexto.Candidaturas.Remove(candidatura);
        await _contexto.SaveChangesAsync();
        return NoContent();
    }
}