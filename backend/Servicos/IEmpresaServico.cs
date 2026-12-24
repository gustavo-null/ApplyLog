namespace ApplyLog.API.Servicos;
using ApplyLog.API.DTOs;
using ApplyLog.API.Modelos;
public interface IEmpresaServico
{
    Task<List<Empresa>> Listar();
    Task<Empresa?> BuscarPorId(int id);
    Task<Empresa> Criar(CriarEmpresaDto dados);
    Task<Empresa?> Atualizar(int id, AtualizarEmpresaDto dados);
    Task<ResultadoExclusaoEmpresa> Excluir(int id);
    
}