using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using LojasEvent;
using MassTransit;

namespace api.makebe.vitrine.Infrastructure.Messaging.Services;

public sealed class LojaVitrineEventPublisher : ILojaVitrineEventPublisher
{

    private readonly IRequestClient<LojasVitrinePublicadasEvent> _client;

    public LojaVitrineEventPublisher(IRequestClient<LojasVitrinePublicadasEvent> client)
    {
        _client = client;
    }
    public async Task<IEnumerable<LojaVitrineDto>> PublishLojasVitrinePublicadasAsync(string tipo, DateTime dataEvento,CancellationToken cancellationToken = default)
    {
        var response = new List<LojaVitrineDto>();
        var contract = new LojasVitrinePublicadasEvent
        {
            Tipo = tipo,
            DataEvento = dataEvento,
            Lojas = new List<LojaVitrineEvent>()
        };

        var responseMessage = await _client
            .GetResponse<LojasVitrinePublicadasEvent>(
                contract,
                cancellationToken);

        response = responseMessage.Message.Lojas.Select(l => new LojaVitrineDto
        {
            Id = l.Id,
            RazaoSocial = l.RazaoSocial,
            NomeImagem = l.NomeImagem,
            TituloImagem = l.TituloImagem,
            UrlImagem = l.UrlImagem

        }).ToList();

        return response;
    }
}
