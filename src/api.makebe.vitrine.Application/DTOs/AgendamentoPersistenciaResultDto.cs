using api.makebe.vitrine.infra.crosscutting.Notifications;

namespace api.makebe.vitrine.Application.DTOs;

public sealed class AgendamentoPersistenciaResultDto
{
    public AgendamentoDTO? Agendamento { get; init; }
    public IEnumerable<Notification> Notifications { get; init; } = Enumerable.Empty<Notification>();
}
