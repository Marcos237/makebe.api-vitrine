using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace api.makebe.vitrine.Application.Services
{
    public sealed class PesquisaAgendamentoAppService : IPesquisaAgendamentoAppService
    {
        private readonly IPesquisarVitrineEventPublisher _publisher;

        public PesquisaAgendamentoAppService(IPesquisarVitrineEventPublisher publisher)
        {
            _publisher = publisher;
        }

        public async Task<IEnumerable<ItemVitrinePesquisaDto>> PesquisarAsync(string termo, CancellationToken cancellationToken = default)
        {
            var dataEvento = DateTime.UtcNow;
            var response = await _publisher.PublishPesquisarVitrineAsync(termo ?? string.Empty, dataEvento, cancellationToken);
            return response;
        }
    }
}
