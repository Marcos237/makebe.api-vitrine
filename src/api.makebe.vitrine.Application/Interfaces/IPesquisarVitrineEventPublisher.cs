using api.makebe.vitrine.Application.DTOs;
using System.Collections.Generic;

namespace api.makebe.vitrine.Application.Interfaces
{
    public interface IPesquisarVitrineEventPublisher
    {
        Task<IEnumerable<ItemVitrinePesquisaDto>> PublishPesquisarVitrineAsync(string termo, DateTime dataEvento, CancellationToken cancellationToken = default);
    }
}
