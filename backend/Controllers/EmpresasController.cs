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

    [HttpPost]
    public async Task <IActionResult> Criar(CriarEmpresaDto dados)
    {
        var empresa = new Empresa();

        empresa.Nome = dados.Nome;
        empresa.Site = dados.Site;

        _contexto.Empresas.Add(empresa);
        await _contexto.SaveChangesAsync();
        return StatusCode(201, empresa);
    }

}