using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.CrossCutting.Shared.Responses;
using Microsoft.AspNetCore.Mvc;

namespace api.makebe.vitrine.Controllers;

[ApiController]
[Route("vitrine")]
public sealed class ColaboradorProfissionalController : ControllerBase
{
    private readonly IColaboradorProfissionalAppService _colaboradorProfissionalAppService;

    public ColaboradorProfissionalController(IColaboradorProfissionalAppService colaboradorProfissionalAppService)
    {
        _colaboradorProfissionalAppService = colaboradorProfissionalAppService;
    }

    [HttpGet("colaborador-profissional")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ColaboradorProfissionalDto>>), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ColaboradorProfissionalDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PublishAsync(int lojaId, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _colaboradorProfissionalAppService.PublishColaboradoresProfissionaisAsync(
                new ColaboradorProfissionalRequestDto { LojaId = lojaId },
                cancellationToken);

            return Accepted(ApiResponse<IEnumerable<ColaboradorProfissionalDto>>.Ok(response));
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ApiResponse<IEnumerable<ColaboradorProfissionalDto>>.Error(ex.Message));
        }
    }
}
