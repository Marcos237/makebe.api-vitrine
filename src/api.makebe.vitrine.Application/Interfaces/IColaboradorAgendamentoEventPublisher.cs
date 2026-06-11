using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IColaboradorAgendamentoEventPublisher
{
    Task<IEnumerable<ColaboradorAgendamentoDto>> PublishColaboradorAgendamentoAsync(int colaboradorId, DateTime dataEvento, CancellationToken cancellationToken = default);
}
