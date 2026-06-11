using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface ILojaVitrineEventPublisher
{
    Task<IEnumerable<LojaVitrineDto>> PublishLojasVitrinePublicadasAsync(string tipo, DateTime dataEvento, CancellationToken cancellationToken = default);
}
