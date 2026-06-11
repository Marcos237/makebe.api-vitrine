using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace api.makebe.vitrine.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ContatoVitrineController : ControllerBase
{
    private readonly IContatoVitrineAppService _contatoVitrineAppService;

    public ContatoVitrineController(IContatoVitrineAppService contatoVitrineAppService)
    {
        _contatoVitrineAppService = contatoVitrineAppService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ContatoVitrineDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        var contatos = await _contatoVitrineAppService.ListarContatosAsync(cancellationToken);
        return Ok(contatos);
    }
}
