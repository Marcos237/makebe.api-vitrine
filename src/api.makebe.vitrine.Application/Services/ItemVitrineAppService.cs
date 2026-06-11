using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.Domain.Repositories;

namespace api.makebe.vitrine.Application.Services;

public sealed class ItemVitrineAppService : IItemVitrineAppService
{
    private readonly IItemVitrineRepository _itemVitrineRepository;

    public ItemVitrineAppService(IItemVitrineRepository itemVitrineRepository)
    {
        _itemVitrineRepository = itemVitrineRepository;
    }

    public async Task<IReadOnlyCollection<ItemVitrineDto>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        var items = await _itemVitrineRepository.GetAllActiveAsync(cancellationToken);

        return items
            .Select(item => new ItemVitrineDto
            {
                Id = item.Id,
                IdSessao = item.IdSessao,
                Titulo = item.Titulo,
                Subtitulo = item.Subtitulo,
                Texto = item.Texto,
                DataCadastro = item.DataCadastro,
                Status = item.Status
            })
            .ToArray();
    }
}
