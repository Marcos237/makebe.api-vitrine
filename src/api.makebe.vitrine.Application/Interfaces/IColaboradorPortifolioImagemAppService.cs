using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IColaboradorPortifolioImagemAppService
{
    Task<IEnumerable<ColaboradorPortifolioImagemDto>> PublishColaboradorPortifolioImagemAsync(ColaboradorPortifolioImagemRequestDto request, CancellationToken cancellationToken = default);
}
