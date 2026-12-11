using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using ColaboradorAgendamentoEvent;
using MassTransit;
using ColaboradorAgendamentoEventItem = ColaboradorAgendamentoEvent.ColaboradorAgendamentoEvent;

namespace api.makebe.vitrine.Infrastructure.Messaging.Services;

public sealed class ColaboradorAgendamentoEventPublisher : IColaboradorAgendamentoEventPublisher
{
    private readonly IRequestClient<ColaboradorAgendamentoPublicadoEvent> _client;

    public ColaboradorAgendamentoEventPublisher(IRequestClient<ColaboradorAgendamentoPublicadoEvent> client)
    {
        _client = client;
    }

    public async Task<IEnumerable<ColaboradorAgendamentoDto>> PublishColaboradorAgendamentoAsync(int colaboradorId, DateTime dataEvento, CancellationToken cancellationToken = default)
    {
        var contract = new ColaboradorAgendamentoPublicadoEvent
        {
            ColaboradorId = colaboradorId,
            DataEvento = dataEvento,
            Agendamentos = new List<ColaboradorAgendamentoEventItem>()
        };

        var responseMessage = await _client.GetResponse<ColaboradorAgendamentoPublicadoEvent>(contract, cancellationToken);

        return responseMessage.Message.Agendamentos.Select(item => new ColaboradorAgendamentoDto
        {
            Id = item.Id,
            IsBloqueadoHoje = item.IsBloqueadoHoje,
            AgendaAbertaInicio = item.AgendaAbertaInicio,
            AgendaAbertaFim = item.AgendaAbertaFim,
            AgendaBloqueadaInicio = item.AgendaBloqueadaInicio,
            AgendaBloqueadaFim = item.AgendaBloqueadaFim,
            UsuarioId = item.UsuarioId,
            DataInicioAgendamento = item.DataInicioAgendamento,
            DataTerminoAgendamento = item.DataTerminoAgendamento,
            IdAgendaSemanaInicio = item.IdAgendaSemanaInicio,
            IdAgendaSemanaFim = item.IdAgendaSemanaFim,
            DiaBloqueado = item.DiaBloqueado,
            Agendamentos = item.Agendamentos.Select(agendamento => new AgendamentoDTO
            {
                Id = agendamento.Id,
                IdAgendaColaborador = agendamento.IdAgendaColaborador,
                IdServico = agendamento.IdServico,
                IdUsuario = agendamento.IdUsuario,
                IdColaborador = agendamento.IdColaborador,
                DescricaoServico = agendamento.DescricaoServico,
                Valor = agendamento.Valor,
                DataInicioAgendamento = agendamento.DataInicioAgendamento,
                DataTerminoAgendamento = agendamento.DataTerminoAgendamento,
                Periodo = agendamento.Periodo

            }),
            Servicos = item.Servicos.Select(servico => new ServicoDTO
            {
                Id = servico.Id,
                Descricao = servico.Descricao,
                Valor = servico.Valor,
                Periodo = servico.Periodo
            })
        });
    }
}
