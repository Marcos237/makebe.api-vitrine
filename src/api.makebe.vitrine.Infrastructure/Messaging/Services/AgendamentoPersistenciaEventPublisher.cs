using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using AgendamentoPersistenciaEvent;
using MassTransit;

namespace api.makebe.vitrine.Infrastructure.Messaging.Services;

public sealed class AgendamentoPersistenciaEventPublisher : IAgendamentoPersistenciaEventPublisher
{
    private readonly IRequestClient<AgendamentoPersistidoEvent> _client;

    public AgendamentoPersistenciaEventPublisher(IRequestClient<AgendamentoPersistidoEvent> client)
    {
        _client = client;
    }

    public async Task<AgendamentoPersistenciaResultDto> PublishAgendamentoPersistenciaAsync(int idServico, int idColaborador, string? idUsuario,
        DateTime dataInicioAgendamento, DateTime dataEvento, CancellationToken cancellationToken = default)
    {
        var contract = new AgendamentoPersistidoEvent
        {
            Agendamento = new AgendamentoPersistenciaEvent.AgendamentoPersistenciaEvent
            {
                IdServico = idServico,
                IdColaborador = idColaborador.ToString(),
                IdUsuario = idUsuario,
                DataInicioAgendamento = dataInicioAgendamento
            },
            UsuarioIdEvent = idUsuario,
            Notifications = new List<api.makebe.vitrine.infra.crosscutting.Notifications.Notification>(),
            DataEvento = dataEvento
        };

        var responseMessage = await _client.GetResponse<AgendamentoPersistidoEvent>(contract, cancellationToken);
        var agendamento = responseMessage.Message.Agendamento;

        return new AgendamentoPersistenciaResultDto
        {
            Agendamento = agendamento == null
                ? null
                : new AgendamentoDTO
                {
                    Id = agendamento.Id,
                    IdLoja = agendamento.IdLoja,
                    RazaoSocial = agendamento.RazaoSocial,
                    IdAgendaColaborador = agendamento.IdAgendaColaborador,
                    IdColaborador = int.TryParse(agendamento.IdColaborador, out var idColaboradorValue) ? idColaboradorValue : 0,
                    NomeColaborador = agendamento.NomeColaborador,
                    IdServico = agendamento.IdServico,
                    DescricaoServico = agendamento.DescricaoServico,
                    Valor = agendamento.Valor,
                    IdUsuario = agendamento.IdUsuario,
                    NomeUsuario = agendamento.NomeUsuario,
                    Data = agendamento.Data,
                    DataInicioAgendamento = agendamento.DataInicioAgendamento,
                    DataTerminoAgendamento = agendamento.DataTerminoAgendamento,
                    DataInicioAgendamentoExtenso = agendamento.DataInicioAgendamentoExtenso,
                    PeriodoInativoInicio = agendamento.PeriodoInativoInicio,
                    PeriodoInativoFim = agendamento.PeriodoInativoFim,
                    Ativo = agendamento.Ativo,
                    Periodo = agendamento.Periodo
                },
            Notifications = responseMessage.Message.Notifications
        };
    }
}
