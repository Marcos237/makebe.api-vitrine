using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IDesativarAgendamentoEventPublisher
{
    Task<DesativarAgendamentoDto> PublishDesativarAgendamentoAsync(int id, CancellationToken cancellationToken = default);
}
