using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using ColaboradoresProfissionalEvent;
using MassTransit;

namespace api.makebe.vitrine.Infrastructure.Messaging.Services;

public sealed class ColaboradorProfissionalEventPublisher : IColaboradorProfissionalEventPublisher
{
    private readonly IRequestClient<ColaboradorProfissionalPublicadoEvent> _client;

    public ColaboradorProfissionalEventPublisher(IRequestClient<ColaboradorProfissionalPublicadoEvent> client)
    {
        _client = client;
    }

    public async Task<IEnumerable<ColaboradorProfissionalDto>> PublishColaboradoresProfissionaisAsync(int lojaId, DateTime dataEvento, CancellationToken cancellationToken = default)
    {
        var contract = new ColaboradorProfissionalPublicadoEvent
        {
            LojaId = lojaId,
            DataEvento = dataEvento,
            ColaboradoresProfissionais = new List<ColaboradorProfissionalEvent>()
        };

        var responseMessage = await _client.GetResponse<ColaboradorProfissionalPublicadoEvent>(contract, cancellationToken);

        return responseMessage.Message.ColaboradoresProfissionais.Select(item => new ColaboradorProfissionalDto
        {
            Id = item.Id,
            ColaboradorId = item.ColaboradorId,
            UsuarioId = item.UsuarioId,
            Nome = item.NomeColaborador,
            LojaId = item.LojaId,
            ServicoId = item.ServicoId,
            DescricaoServico = item.DescricaoServico,
            UrlImagem = item.UrlImagem,
            IsAgendaVisible = item.IsAgendaVisible
        }).ToList();
    }
}
