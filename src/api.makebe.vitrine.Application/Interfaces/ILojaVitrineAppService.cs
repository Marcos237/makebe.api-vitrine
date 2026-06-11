using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface ILojaVitrineAppService
{
    Task<IEnumerable<LojaVitrineDto>> PublishLojasVitrineAsync(LojaVitrineTestRequestDto request, CancellationToken cancellationToken = default);
}
