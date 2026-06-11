using api.makebe.vitrine.Application.DTOs;
using System.Collections.Generic;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IPesquisaAgendamentoAppService
{
    Task<IEnumerable<ItemVitrinePesquisaDto>> PesquisarAsync(string termo, CancellationToken cancellationToken = default);
}
