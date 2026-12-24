namespace ApplyLog.API.Servicos;
using ApplyLog.API.Dados;
using ApplyLog.API.Modelos;
using Microsoft.EntityFrameworkCore;
using ApplyLog.API.DTOs;

public class EmpresaServico : IEmpresaServico
{
    private readonly ApplyLogContexto _contexto;

    public EmpresaServico(ApplyLogContexto contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<Empresa>> Listar()
    {
        var empresas = await _contexto.Empresas.ToListAsync();
        return empresas;
    }    

    public async Task<Empresa?> BuscarPorId(int id)
    {
        var empresa = await _contexto.Empresas.FindAsync(id);
        return empresa;
    }

    public async Task<Empresa> Criar(CriarEmpresaDto dados)
    {
        var empresa = new Empresa();
        PreencherEmpresa(empresa, dados);
        _contexto.Add(empresa);
        await _contexto.SaveChangesAsync();
        return empresa;

    }

    private void PreencherEmpresa(Empresa empresa, EmpresaBaseDto dados)
    {
        empresa.Nome = dados.Nome;
        empresa.Site = dados.Site;
    }

    public async Task<Empresa?> Atualizar(int id, AtualizarEmpresaDto dados)
    {
        var empresa = await _contexto.Empresas.FindAsync(id);
        if(empresa == null)
        {
            return null;
        }
        PreencherEmpresa(empresa, dados);
        await _contexto.SaveChangesAsync();
        return empresa;
    }

    public async Task<ResultadoExclusaoEmpresa> Excluir(int id)
    {
        var empresa = await _contexto.Empresas.FindAsync(id);
        if(empresa == null)
        {
            return ResultadoExclusaoEmpresa.NaoEncontrada;
        }

        var possuiCandidatura = await _contexto.Candidaturas.
        AnyAsync(e => e.EmpresaId == id);

        if (possuiCandidatura)
        {
            return ResultadoExclusaoEmpresa.PossuiCandidaturas;
        }

        _contexto.Remove(empresa);
        await _contexto.SaveChangesAsync();
        return ResultadoExclusaoEmpresa.Excluida;
        
    }
}