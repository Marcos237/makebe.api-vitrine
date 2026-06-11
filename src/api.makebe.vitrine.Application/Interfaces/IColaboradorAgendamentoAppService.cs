using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IColaboradorAgendamentoAppService
{
    Task<IEnumerable<ColaboradorAgendamentoDto>> PublishColaboradorAgendamentoAsync(ColaboradorAgendamentoRequestDto request, CancellationToken cancellationToken = default);
}
