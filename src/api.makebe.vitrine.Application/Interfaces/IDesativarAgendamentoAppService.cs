using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IDesativarAgendamentoAppService
{
    Task<DesativarAgendamentoDto> PublishDesativarAgendamentoAsync(DesativarAgendamentoRequestDto request, CancellationToken cancellationToken = default);
}
