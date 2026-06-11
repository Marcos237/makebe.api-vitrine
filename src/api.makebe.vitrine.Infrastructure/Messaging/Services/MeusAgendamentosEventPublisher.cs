using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.agenda.infra.crosscutting.Entidades;
using MassTransit;
using MeusAgendamentosEvent;

namespace api.makebe.vitrine.Infrastructure.Messaging.Services;

public sealed class MeusAgendamentosEventPublisher : IMeusAgendamentosEventPublisher
{
    private readonly IRequestClient<MeusAgendamentosPublicadoEvent> _client;

    public MeusAgendamentosEventPublisher(IRequestClient<MeusAgendamentosPublicadoEvent> client)
    {
        _client = client;
    }

    public async Task<PaginacaoDto<MeuAgendamentoDto>> PublishMeusAgendamentosAsync(string usuarioId, int paginaAtual, int quantidadePagina, DateTime dataEvento, CancellationToken cancellationToken = default)
    {
        var contract = new MeusAgendamentosPublicadoEvent
        {
            UsuarioIdEvent = usuarioId,
            DataEvento = dataEvento,
            Paginacao = new PaginacaoEvent<MeuAgendamentoEvent>
            {
                paginaAtual = paginaAtual,
                quantidadePagina = quantidadePagina,
                objetos = new List<MeuAgendamentoEvent>()
            }
        };

        var responseMessage = await _client.GetResponse<MeusAgendamentosPublicadoEvent>(contract, cancellationToken);

        return new PaginacaoDto<MeuAgendamentoDto>
        {
            PaginaAtual = responseMessage.Message.Paginacao.paginaAtual,
            QuantidadePagina = responseMessage.Message.Paginacao.quantidadePagina,
            RegistroInicial = responseMessage.Message.Paginacao.registroInicial,
            Total = responseMessage.Message.Paginacao.total,
            TotalPaginas = responseMessage.Message.Paginacao.totalPaginas,
            Objetos = responseMessage.Message.Paginacao.objetos?.Select(item => new MeuAgendamentoDto
            {
                Id = item.Id,
                IdUsuario = item.IdUsuario,
                DataInicioAgendamento = item.DataInicioAgendamento,
                DataTerminoAgendamento = item.DataTerminoAgendamento,
                DescricaoServico = item.DescricaoServico,
                IdColaborador = item.IdColaborador,
                IdColaboradorUsuario = item.IdColaboradorUsuario,
                NomeColaborador = item.NomeColaborador,
                EhDesativado = item.EhDesativado
            }) ?? Enumerable.Empty<MeuAgendamentoDto>()
        };
    }
}
