using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.CrossCutting.Shared.Helpers;
using api.makebe.vitrine.CrossCutting.Shared.Responses;
using Microsoft.AspNetCore.Mvc;

namespace api.makebe.vitrine.Controllers;

[ApiController]
[Route("vitrine")]
public sealed class LojaVitrineController : ControllerBase
{
    private readonly ILojaVitrineAppService _lojaVitrineAppService;

    public LojaVitrineController(ILojaVitrineAppService lojaVitrineAppService)
    {
        _lojaVitrineAppService = lojaVitrineAppService;
    }

    [HttpGet("loja")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LojaVitrineDto>>), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LojaVitrineDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PublishAsync(string? tipo, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _lojaVitrineAppService.PublishLojasVitrineAsync(new LojaVitrineTestRequestDto { Tipo = tipo }, cancellationToken);
            return Accepted(ApiResponse<IEnumerable<LojaVitrineDto>>.Ok(response));
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ApiResponse<IEnumerable<LojaVitrineDto>>.Error(ex.Message));
        }
    }
}
