// Arquivo: Contatos.Infrastructure\Services\ContatoService.cs
// Propósito: implementa o contrato IContatoService chamando a API pelo ApiClient.

using Contatos.Application.DTOs;
using Contatos.Application.Interfaces;
using Contatos.Domain.Entities;

namespace Contatos.Infrastructure.Services;

public class ContatoService : IContatoService
{
    // Rota sem barra inicial: é somada à URL base do appsettings.json
    private const string Rota = "api/contatos";
    private readonly ApiClient _api;

    public ContatoService(ApiClient api)
    {
        _api = api;
    }

    // GET /api/contatos
    public async Task<List<Contato>> ObterTodosAsync()
    {
        var dtos = await _api.GetAsync<List<ContatoDto>>(Rota);
        return dtos?.Select(ParaEntidade).ToList() ?? new List<Contato>();
    }

    // GET /api/contatos/{id}  (404 vira null)
    public async Task<Contato?> ObterPorIdAsync(int id)
    {
        var dto = await _api.GetOuNuloAsync<ContatoDto>($"{Rota}/{id}");
        return dto == null ? null : ParaEntidade(dto);
    }

    // POST /api/contatos
    public async Task<Contato> CriarAsync(Contato contato)
    {
        var corpo = ParaRequest(contato);
        var dto = await _api.PostAsync<ContatoDto>(Rota, corpo);
        return ParaEntidade(dto);
    }

    // PUT /api/contatos/{id}
    public async Task AtualizarAsync(Contato contato)
    {
        await _api.PutAsync($"{Rota}/{contato.Id}", ParaRequest(contato));
    }

    // DELETE /api/contatos/{id}
    public async Task DeletarAsync(int id)
    {
        await _api.DeleteAsync($"{Rota}/{id}");
    }

    // ---------- Conversões (DTO <-> Entidade) ----------
    private static Contato ParaEntidade(ContatoDto dto)
    {
        return new Contato
        {
            Id = dto.Id,
            Nome = dto.Nome,
            Telefone = dto.Telefone,
            Email = dto.Email
        };
    }

    private static ContatoRequestDto ParaRequest(Contato c)
    {
        return new ContatoRequestDto
        {
            Nome = c.Nome,
            Telefone = c.Telefone,
            Email = c.Email
        };
    }
}
