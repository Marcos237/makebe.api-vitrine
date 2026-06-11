using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IItemVitrineAppService
{
    Task<IReadOnlyCollection<ItemVitrineDto>> GetAllActiveAsync(CancellationToken cancellationToken = default);
}
