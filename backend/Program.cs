using Microsoft.EntityFrameworkCore;
using ApplyLog.API.Dados;
using ApplyLog.API.Servicos;

var builder = WebApplication.CreateBuilder(args);
var conexao = builder.Configuration.GetConnectionString("ConexaoPadrao")
    ?? throw new InvalidOperationException("Conexão não configurada ");

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplyLogContexto>(opcoes =>
{
    
    opcoes.UseMySQL(conexao);
});
builder.Services.AddScoped<IEmpresaServico, EmpresaServico>();
builder.Services.AddScoped<ICandidaturaServico, CandidaturaServico>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
