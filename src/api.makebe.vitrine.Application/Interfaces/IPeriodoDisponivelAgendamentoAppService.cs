using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IPeriodoDisponivelAgendamentoAppService
{
    Task<IEnumerable<PeriodoDisponivelAgendamentoDto>> PublishPeriodoDisponivelAgendamentoAsync(PeriodoDisponivelAgendamentoRequestDto request, CancellationToken cancellationToken = default);
}
