using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.CrossCutting.Shared.Responses;
using Microsoft.AspNetCore.Mvc;

namespace api.makebe.vitrine.Controllers;

[ApiController]
[Route("vitrine")]
public sealed class PesquisaAgendamentoController : ControllerBase
{
    private readonly IPesquisaAgendamentoAppService _pesquisaAppService;

    public PesquisaAgendamentoController(IPesquisaAgendamentoAppService pesquisaAppService)
    {
        _pesquisaAppService = pesquisaAppService;
    }

    [HttpGet("pesquisa")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ItemVitrinePesquisaDto>>), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ItemVitrinePesquisaDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAsync(string termo, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _pesquisaAppService.PesquisarAsync(termo, cancellationToken);
            return Accepted(ApiResponse<IEnumerable<ItemVitrinePesquisaDto>>.Ok(response));
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ApiResponse<IEnumerable<ItemVitrinePesquisaDto>>.Error(ex.Message));
        }
    }
}
