using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.Domain.Repositories;

namespace api.makebe.vitrine.Application.Services;

public sealed class ServicosVitrineAppService : IServicosVitrineAppService
{
    private readonly IServicosVitrineRepository _servicosVitrineRepository;

    public ServicosVitrineAppService(IServicosVitrineRepository servicosVitrineRepository)
    {
        _servicosVitrineRepository = servicosVitrineRepository;
    }

    public async Task<IReadOnlyCollection<ServicosVitrineDto>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        var items = await _servicosVitrineRepository.GetAllActiveAsync(cancellationToken);

        return items
            .Select(item => new ServicosVitrineDto
            {
                Id = item.Id,
                Titulo = item.Titulo,
                Subtitulo = item.Subtitulo,
                Texto = item.Texto,
                Categoria = item.Categoria,
                UrlImagem = item.UrlImagem,
                DataCadastro = item.DataCadastro,
                Status = item.Status
            })
            .ToArray();
    }
}
