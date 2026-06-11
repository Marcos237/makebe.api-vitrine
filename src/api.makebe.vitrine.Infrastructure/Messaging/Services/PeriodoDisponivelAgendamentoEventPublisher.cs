using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using MassTransit;
using PeriodoDisponivelAgendamentoEvent;

namespace api.makebe.vitrine.Infrastructure.Messaging.Services;

public sealed class PeriodoDisponivelAgendamentoEventPublisher : IPeriodoDisponivelAgendamentoEventPublisher
{
    private readonly IRequestClient<PeriodoDisponivelAgendamentoPublicadoEvent> _client;

    public PeriodoDisponivelAgendamentoEventPublisher(IRequestClient<PeriodoDisponivelAgendamentoPublicadoEvent> client)
    {
        _client = client;
    }

    public async Task<IEnumerable<PeriodoDisponivelAgendamentoDto>> PublishPeriodoDisponivelAgendamentoAsync(int codigoServico, int codigoColaboradorId, DateTime dataEscolhida, DateTime dataEvento, CancellationToken cancellationToken = default)
    {
        var contract = new PeriodoDisponivelAgendamentoPublicadoEvent
        {
            IdServico = codigoServico,
            IdColaborador = codigoColaboradorId,
            Data = dataEscolhida,
            DataEvento = dataEvento,
            Periodos = new List<PeriodoEvent>()
        };

        var responseMessage = await _client.GetResponse<PeriodoDisponivelAgendamentoPublicadoEvent>(contract, cancellationToken);

        return responseMessage.Message.Periodos.Select(periodo => new PeriodoDisponivelAgendamentoDto
        {
            Inicio = periodo.Inicio,
            Fim = periodo.Fim,
            IsAgendado = periodo.IsAgendado
        });
    }
}
