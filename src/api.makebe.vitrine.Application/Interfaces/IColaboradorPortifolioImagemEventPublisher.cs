using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IColaboradorPortifolioImagemEventPublisher
{
    Task<IEnumerable<ColaboradorPortifolioImagemDto>> PublishColaboradorPortifolioImagemAsync(int id, DateTime dataEvento, CancellationToken cancellationToken = default);
}
