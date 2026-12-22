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

        var candidaturas = await ProjetarCandidaturas(consulta)
        .OrderByDescending(c => c.DataCandidatura)
        .ToArrayAsync();
        
        return Ok(candidaturas);
    }

    [HttpPost]
    public async Task <IActionResult> Criar(CriarCandidaturaDto dados)
    {
        var empresaExiste = await EmpresaExiste(dados.EmpresaId);

        if (!empresaExiste)
        {
            return BadRequest("A empresa informada não existe.");
        }
            
        var candidatura = new Candidatura();

        PreencherCandidatura(candidatura, dados);

        _contexto.Candidaturas.Add(candidatura);
        await _contexto.SaveChangesAsync();
        return StatusCode(201, candidatura);

    }

    [HttpGet("{id:int}")]

    public async Task <IActionResult> BuscarPorId(int id)
    {
        var consulta = _contexto.Candidaturas.Where(c => c.Id == id);

        var candidatura = await ProjetarCandidaturas(consulta)
        .FirstOrDefaultAsync();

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

        var empresaExiste = await EmpresaExiste(dados.EmpresaId);

        if (!empresaExiste)
        {
            return BadRequest("Empresa não encontrada.");
        }

        PreencherCandidatura(candidatura, dados);
        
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

    private IQueryable<CandidaturaRespostaDto> ProjetarCandidaturas(IQueryable<Candidatura> consulta)
    {
        return consulta.Select(c => new CandidaturaRespostaDto
        {
            Id = c.Id,
            EmpresaId = c.EmpresaId,
            NomeEmpresa = c.Empresa!.Nome,
            Cargo = c.Cargo,
            Modalidade = c.Modalidade,
            Status = c.Status,
            Remuneracao = c.Remuneracao,
            DataCandidatura = c.DataCandidatura,
            LinkVaga = c.LinkVaga,
            Observacoes = c.Observacoes

        });
    }

    private void PreencherCandidatura (Candidatura candidatura, CandidaturaBaseDto dados)
    {
        candidatura.EmpresaId = dados.EmpresaId;
        candidatura.Cargo = dados.Cargo;
        candidatura.Modalidade = dados.Modalidade;
        candidatura.Status = dados.Status;
        candidatura.Remuneracao = dados.Remuneracao;
        candidatura.DataCandidatura = dados.DataCandidatura!.Value;
        candidatura.LinkVaga = dados.LinkVaga;
        candidatura.Observacoes = dados.Observacoes;
    }

    private async Task <bool> EmpresaExiste(int id)
    {
        var empresaExiste = await _contexto.Empresas
        .AnyAsync(e => e.Id == id);
        return empresaExiste;
    }
    
}