using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using MassTransit;
using PesquisarVitrineEvent;
using System.Collections.Generic;
using System.Linq;

namespace api.makebe.vitrine.Infrastructure.Messaging.Services
{
    public sealed class PesquisarVitrineEventPublisher : IPesquisarVitrineEventPublisher
    {
        private readonly IRequestClient<PesquisarVitrineMessage> _client;

        public PesquisarVitrineEventPublisher(IRequestClient<PesquisarVitrineMessage> client)
        {
            _client = client;
        }

        public async Task<IEnumerable<ItemVitrinePesquisaDto>> PublishPesquisarVitrineAsync(
            string termo,
            DateTime dataEvento,
            CancellationToken cancellationToken = default)
        {

            var response = await _client.GetResponse<IPesquisarVitrineResponse>(
                new PesquisarVitrineMessage
                {
                    Termo = termo
                },
                cancellationToken);

            return response.Message.Itens.Select(i => new ItemVitrinePesquisaDto
            {
                IdLoja = i.IdLoja,
                RazaoSocial = i.RazaoSocial,
                DescricaoCategoria = i.DescricaoCategoria,
                UrlImagem = i.UrlImagem
            });
        }
    }
}
