using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using EnderecoLojaEvent;
using MassTransit;
using EnderecoLojaEventItem = EnderecoLojaEvent.EnderecoLojaEvent;

namespace api.makebe.vitrine.Infrastructure.Messaging.Services;

public sealed class LojaEnderecoEventPublisher : ILojaEnderecoEventPublisher
{
    private readonly IRequestClient<EnderecoLojaPublicadoEvent> _client;

    public LojaEnderecoEventPublisher(IRequestClient<EnderecoLojaPublicadoEvent> client)
    {
        _client = client;
    }

    public async Task<IEnumerable<LojaEnderecoDto>> PublishLojasEnderecoAsync(int id, DateTime dataEvento, CancellationToken cancellationToken = default)
    {
        var contract = new EnderecoLojaPublicadoEvent
        {
            Id = id,
            DataEvento = dataEvento,
            Lojas = new List<EnderecoLojaEventItem>()
        };

        var responseMessage = await _client.GetResponse<EnderecoLojaPublicadoEvent>(contract, cancellationToken);

        return responseMessage.Message.Lojas.Select(item => new LojaEnderecoDto
        {
            Id = item.Id,
            RazaoSocial = item.RazaoSocial,
            Telefone = item.Telefone,
            Email = item.Email,
            Texto = item.Texto,
            CEP = item.CEP,
            Cidade = item.Cidade,
            Logradouro = item.Logradouro,
            Numero = item.Numero,
            Estado = item.Estado,
            Complemento = item.Complemento,
            Status = item.Status
        }).ToList();
    }
}
