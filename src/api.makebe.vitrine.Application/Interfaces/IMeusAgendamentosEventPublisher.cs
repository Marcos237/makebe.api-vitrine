using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IMeusAgendamentosEventPublisher
{
    Task<PaginacaoDto<MeuAgendamentoDto>> PublishMeusAgendamentosAsync(string usuarioId, int paginaAtual, int quantidadePagina, DateTime dataEvento, CancellationToken cancellationToken = default);
}
