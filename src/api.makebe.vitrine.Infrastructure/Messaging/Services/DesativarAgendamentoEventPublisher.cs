using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using DesativarAgendamentoEvent;
using MassTransit;

namespace api.makebe.vitrine.Infrastructure.Messaging.Services;

public sealed class DesativarAgendamentoEventPublisher : IDesativarAgendamentoEventPublisher
{
    private readonly IRequestClient<DesativarAgendamentoMessage> _client;

    public DesativarAgendamentoEventPublisher(IRequestClient<DesativarAgendamentoMessage> client)
    {
        _client = client;
    }

    public async Task<DesativarAgendamentoDto> PublishDesativarAgendamentoAsync(int id, CancellationToken cancellationToken = default)
    {
        var contract = new DesativarAgendamentoMessage
        {
            Id = id
        };

        var responseMessage = await _client.GetResponse<DesativarAgendamentoResponse>(contract, cancellationToken);

        return new DesativarAgendamentoDto
        {
            Sucesso = responseMessage.Message.Sucesso
        };
    }
}
