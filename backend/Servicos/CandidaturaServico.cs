namespace ApplyLog.API.Servicos;

using ApplyLog.API.Dados;
using Microsoft.EntityFrameworkCore;
using ApplyLog.API.Modelos;
using ApplyLog.API.DTOs;

public class CandidaturaServico : ICandidaturaServico
{
    private readonly ApplyLogContexto _contexto;

    public CandidaturaServico(ApplyLogContexto contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<CandidaturaRespostaDto>> Listar(
    string? status,
    string? modalidade,
    string? cargo,
    string? empresa)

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
        .ToListAsync();

        return candidaturas;

    }

    public async Task<CandidaturaRespostaDto?> BuscarPorId(int id)
    {
        var candidatura = await ProjetarCandidaturas(_contexto.Candidaturas)
        .FirstOrDefaultAsync(c => c.Id == id);

        return candidatura;
    }

    public async Task<Candidatura?> Criar(CriarCandidaturaDto dados)
    {
        var empresaExiste = await EmpresaExiste(dados.EmpresaId);
        if (!empresaExiste)
        {
            return null;
        }

        var candidatura = new Candidatura();

        PreencherCandidatura(candidatura, dados);
        _contexto.Candidaturas.Add(candidatura);
        await _contexto.SaveChangesAsync();
        return candidatura;

    }

    public async Task<(ResultadoAtualizacaoCandidatura Resultado, Candidatura? Candidatura)> Atualizar(int id, AtualizarCandidaturaDto dados)
    {
        var candidatura = await _contexto.Candidaturas.FindAsync(id);
        if (candidatura == null)
        {
            return (ResultadoAtualizacaoCandidatura.NaoEncontrada, null);
        }

        var empresaExiste = await EmpresaExiste(dados.EmpresaId);
        if (!empresaExiste)
        {
            return (ResultadoAtualizacaoCandidatura.EmpresaInexistente, null);
        }

        PreencherCandidatura(candidatura, dados);
        await _contexto.SaveChangesAsync();
        return (ResultadoAtualizacaoCandidatura.Atualizada, candidatura);
    }

    public async Task<bool> Excluir(int id)
    {
        var candidatura = await _contexto.Candidaturas.FindAsync(id);
        if (candidatura == null)
        {
            return false;
        }

        _contexto.Candidaturas.Remove(candidatura);
        await _contexto.SaveChangesAsync();
        return true;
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

    private void PreencherCandidatura(Candidatura candidatura, CandidaturaBaseDto dados)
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

    private async Task<bool> EmpresaExiste(int id)
    {
        var empresaExiste = await _contexto.Empresas
        .AnyAsync(e => e.Id == id);
        return empresaExiste;
    }


}
