using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IServicosVitrineAppService
{
    Task<IReadOnlyCollection<ServicosVitrineDto>> GetAllActiveAsync(CancellationToken cancellationToken = default);
}
