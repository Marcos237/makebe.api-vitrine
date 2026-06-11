using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IPeriodoDisponivelAgendamentoEventPublisher
{
    Task<IEnumerable<PeriodoDisponivelAgendamentoDto>> PublishPeriodoDisponivelAgendamentoAsync(int codigoServico, int codigoColaboradorId, DateTime dataEscolhida, DateTime dataEvento, CancellationToken cancellationToken = default);
}
