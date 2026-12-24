namespace ApplyLog.API.Servicos;
using ApplyLog.API.Modelos;
using ApplyLog.API.DTOs;

public interface ICandidaturaServico
{
    Task<List<CandidaturaRespostaDto>> Listar(
        string? status,
        string? modalidade,
        string? cargo,
        string? empresa);
    Task<CandidaturaRespostaDto?> BuscarPorId(int id);
    Task<Candidatura?> Criar(CriarCandidaturaDto dados);
    Task<(ResultadoAtualizacaoCandidatura Resultado, Candidatura? Candidatura)> Atualizar(int id, AtualizarCandidaturaDto dados);
    Task<bool> Excluir(int id);
}