using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;

namespace api.makebe.vitrine.Application.Services;

public sealed class DesativarAgendamentoAppService : IDesativarAgendamentoAppService
{
    private readonly IDesativarAgendamentoEventPublisher _desativarAgendamentoEventPublisher;

    public DesativarAgendamentoAppService(IDesativarAgendamentoEventPublisher desativarAgendamentoEventPublisher)
    {
        _desativarAgendamentoEventPublisher = desativarAgendamentoEventPublisher;
    }

    public async Task<DesativarAgendamentoDto> PublishDesativarAgendamentoAsync(DesativarAgendamentoRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return await _desativarAgendamentoEventPublisher.PublishDesativarAgendamentoAsync(request.Id, cancellationToken);
    }
}
