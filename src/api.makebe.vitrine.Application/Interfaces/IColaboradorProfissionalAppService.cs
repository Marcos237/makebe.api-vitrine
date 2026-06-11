using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IColaboradorProfissionalAppService
{
    Task<IEnumerable<ColaboradorProfissionalDto>> PublishColaboradoresProfissionaisAsync(ColaboradorProfissionalRequestDto request, CancellationToken cancellationToken = default);
}
