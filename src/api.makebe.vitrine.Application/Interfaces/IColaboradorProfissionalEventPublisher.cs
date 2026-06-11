using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IColaboradorProfissionalEventPublisher
{
    Task<IEnumerable<ColaboradorProfissionalDto>> PublishColaboradoresProfissionaisAsync(int lojaId, DateTime dataEvento, CancellationToken cancellationToken = default);
}
