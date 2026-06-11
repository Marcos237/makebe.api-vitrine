using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using ColaboradoresProfissionalEvent;
using MassTransit;

namespace api.makebe.vitrine.Infrastructure.Messaging.Services;

public sealed class ColaboradorPortifolioImagemEventPublisher : IColaboradorPortifolioImagemEventPublisher
{
    private readonly IRequestClient<ColaboradorPortifolioImagemPublicadoEvent> _client;

    public ColaboradorPortifolioImagemEventPublisher(IRequestClient<ColaboradorPortifolioImagemPublicadoEvent> client)
    {
        _client = client;
    }

    public async Task<IEnumerable<ColaboradorPortifolioImagemDto>> PublishColaboradorPortifolioImagemAsync(int id, DateTime dataEvento, CancellationToken cancellationToken = default)
    {
        var contract = new ColaboradorPortifolioImagemPublicadoEvent
        {
            Id = id,
            DataEvento = dataEvento,
            Imagens = new List<ColaboradorPortifolioImagemEvent>()
        };

        var responseMessage = await _client.GetResponse<ColaboradorPortifolioImagemPublicadoEvent>(contract, cancellationToken);

        return responseMessage.Message.Imagens.Select(item => new ColaboradorPortifolioImagemDto
        {
            NomeImagem = item.NomeImagem,
            UrlImagem = item.UrlImagem,
            TituloImagem = item.TituloImagem,
            ColaboradorId = item.ColaboradorId,
            UsuarioId = item.UsuarioId,
            NomeColaborador = item.NomeColaborador,
            Telefone = item.Telefone,
            Email = item.Email,
            Texto = item.Texto,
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
                DataTerminoAgendamento = agendamento.DataTerminoAgendamento
            }).ToList() 
        }).ToList();
    }
}
