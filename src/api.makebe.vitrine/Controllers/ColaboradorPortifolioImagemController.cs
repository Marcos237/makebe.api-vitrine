using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.CrossCutting.Shared.Responses;
using Microsoft.AspNetCore.Mvc;

namespace api.makebe.vitrine.Controllers;

[ApiController]
[Route("vitrine")]
public sealed class ColaboradorPortifolioImagemController : ControllerBase
{
    private readonly IColaboradorPortifolioImagemAppService _colaboradorPortifolioImagemAppService;

    public ColaboradorPortifolioImagemController(IColaboradorPortifolioImagemAppService colaboradorPortifolioImagemAppService)
    {
        _colaboradorPortifolioImagemAppService = colaboradorPortifolioImagemAppService;
    }

    [HttpGet("colaborador-portifolio-imagem")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ColaboradorPortifolioImagemDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ColaboradorPortifolioImagemDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PublishAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _colaboradorPortifolioImagemAppService.PublishColaboradorPortifolioImagemAsync(
                new ColaboradorPortifolioImagemRequestDto { Id = id },
                cancellationToken);

            return Ok(ApiResponse<IEnumerable<ColaboradorPortifolioImagemDto>>.Ok(response));
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ApiResponse<IEnumerable<ColaboradorPortifolioImagemDto>>.Error(ex.Message));
        }
    }
}
