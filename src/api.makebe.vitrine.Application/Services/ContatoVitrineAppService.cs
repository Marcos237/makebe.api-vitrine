using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.Domain.Repositories;

namespace api.makebe.vitrine.Application.Services;

public sealed class ContatoVitrineAppService : IContatoVitrineAppService
{
    private readonly IContatoVitrineRepository _contatoVitrineRepository;

    public ContatoVitrineAppService(IContatoVitrineRepository contatoVitrineRepository)
    {
        _contatoVitrineRepository = contatoVitrineRepository;
    }

    public async Task<List<ContatoVitrineDto>> ListarContatosAsync(CancellationToken cancellationToken = default)
    {
        var contatos = await _contatoVitrineRepository.ListarContatosAsync(cancellationToken);

        return contatos
            .Select(contato => new ContatoVitrineDto
            {
                Id = contato.Id,
                Titulo = contato.Titulo,
                Descricao = contato.Descricao
            })
            .ToList();
    }
}
